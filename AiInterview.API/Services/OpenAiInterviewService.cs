using System.Text;
using System.Text.Json;
using AiInterview.API.Configuration;
using AiInterview.API.DTOs.AI;
using AiInterview.API.Interfaces.Services;
using Microsoft.Extensions.Options;

namespace AiInterview.API.Services;

public class OpenAiInterviewService : IAIService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly AiSettings _settings;
    private readonly ILogger<OpenAiInterviewService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly string[] FallbackQuestions =
    [
        "Describe your experience with software development.",
        "What is your approach to debugging a complex issue?",
        "How do you ensure code quality in your projects?",
        "Describe a challenging technical problem you have solved.",
        "How do you stay up to date with new technologies?"
    ];

    public OpenAiInterviewService(
        IHttpClientFactory httpClientFactory,
        IOptions<AiSettings> settings,
        ILogger<OpenAiInterviewService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<List<string>> GenerateQuestionsAsync(string role, string level, int count)
    {
        var prompt = $"Generate {count} technical interview questions for a {level} {role}. " +
                     "Return only a JSON array of strings.";

        try
        {
            var content = await SendRequestAsync(prompt);

            var start = content.IndexOf('[');
            var end = content.LastIndexOf(']');

            if (start >= 0 && end > start)
            {
                var questions = JsonSerializer.Deserialize<List<string>>(content[start..(end + 1)]);
                if (questions is { Count: > 0 })
                    return questions;
            }

            _logger.LogWarning("AI returned unparseable question list. Using fallback.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GenerateQuestionsAsync failed. Using fallback questions.");
        }

        return FallbackQuestions.Take(count).ToList();
    }

    public async Task<(int Score, string Feedback)> EvaluateAnswerAsync(string question, string answer)
    {
        var prompt = $$"""
            Evaluate the following answer for the question. Give score out of 10 and short feedback.

            Question: {{question}}
            Answer: {{answer}}

            Return JSON:
            {
              "score": number,
              "feedback": "text"
            }
            """;

        try
        {
            var content = await SendRequestAsync(prompt);

            var start = content.IndexOf('{');
            var end = content.LastIndexOf('}');

            if (start >= 0 && end > start)
            {
                var result = JsonSerializer.Deserialize<EvaluationResponseDto>(content[start..(end + 1)], JsonOptions);
                if (result != null)
                    return (Math.Clamp(result.Score, 0, 10), result.Feedback);
            }

            _logger.LogWarning("AI returned unparseable evaluation. Using default score.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "EvaluateAnswerAsync failed. Returning default score.");
        }

        return (5, "AI evaluation is temporarily unavailable. Your answer has been saved.");
    }

    private async Task<string> SendRequestAsync(string userPrompt)
    {
        var client = _httpClientFactory.CreateClient("OpenAiClient");

        var requestBody = new OpenAiRequest
        {
            Model = _settings.Model,
            MaxTokens = _settings.MaxTokens,
            Temperature = _settings.Temperature,
            Messages =
            [
                new OpenAiMessage { Role = "system", Content = "You are an expert technical interviewer. Always return valid JSON as instructed." },
                new OpenAiMessage { Role = "user",   Content = userPrompt }
            ]
        };

        var json = JsonSerializer.Serialize(requestBody, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        });

        using var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await client.PostAsync(string.Empty, httpContent);
        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync();
        var parsed = JsonSerializer.Deserialize<OpenAiResponse>(responseJson, JsonOptions);

        return parsed?.Choices.FirstOrDefault()?.Message.Content ?? string.Empty;
    }
}
