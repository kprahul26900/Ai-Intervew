using System.Text;
using System.Text.Json;
using AiInterview.API.Configuration;
using AiInterview.API.Interfaces.Services;
using Microsoft.Extensions.Options;

namespace AiInterview.API.Services;

public class AiService : IAiService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly AiSettings _settings;
    private readonly ILogger<AiService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public AiService(IHttpClientFactory httpClientFactory, IOptions<AiSettings> settings, ILogger<AiService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<List<string>> GenerateQuestionsAsync(string role, string level, int count)
    {
        var systemPrompt = $"You are an expert technical interviewer. Generate exactly {count} interview questions for a {level} {role} position. Return ONLY a valid JSON array of strings, no markdown, no explanation. Example: [\"Question 1\",\"Question 2\"]";
        var userPrompt = $"Generate {count} technical interview questions for a {level} {role}.";

        try
        {
            var content = await SendClaudeRequestAsync(systemPrompt, userPrompt);

            var start = content.IndexOf('[');
            var end = content.LastIndexOf(']');
            if (start >= 0 && end > start)
                content = content[start..(end + 1)];

            var questions = JsonSerializer.Deserialize<List<string>>(content, JsonOptions);
            if (questions != null && questions.Count > 0)
                return questions;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate questions via AI. Falling back to defaults.");
        }

        return Enumerable.Range(1, count)
            .Select(i => $"Question {i}: Describe your experience with {role} at {level} level.")
            .ToList();
    }

    public async Task<AiEvaluationResult> EvaluateAnswerAsync(string question, string answer, string role, string level)
    {
        var systemPrompt = "You are an expert technical interviewer evaluating a candidate's answer. " +
            "Return ONLY valid JSON matching this exact schema (no markdown, no extra text): " +
            "{\"score\":<integer 0-10>,\"feedback\":\"<string>\",\"strengths\":[\"<string>\"],\"weaknesses\":[\"<string>\"],\"improvements\":[\"<string>\"]}";

        var userPrompt = $"Role: {role} ({level} level)\nQuestion: {question}\nCandidate Answer: {answer}\n\nEvaluate the answer.";

        try
        {
            var content = await SendClaudeRequestAsync(systemPrompt, userPrompt);

            var start = content.IndexOf('{');
            var end = content.LastIndexOf('}');
            if (start >= 0 && end > start)
                content = content[start..(end + 1)];

            var result = JsonSerializer.Deserialize<AiEvaluationResult>(content, JsonOptions);
            if (result != null)
                return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to evaluate answer via AI.");
        }

        return new AiEvaluationResult
        {
            Score = 0,
            Feedback = "AI evaluation is temporarily unavailable. Your answer has been saved.",
            Strengths = new List<string>(),
            Weaknesses = new List<string>(),
            Improvements = new List<string> { "Please try submitting again later for AI evaluation." }
        };
    }

    private async Task<string> SendClaudeRequestAsync(string systemPrompt, string userPrompt)
    {
        var client = _httpClientFactory.CreateClient("AiClient");

        var requestBody = new
        {
            model = _settings.Model,
            max_tokens = _settings.MaxTokens,
            system = systemPrompt,
            messages = new[] { new { role = "user", content = userPrompt } }
        };

        var json = JsonSerializer.Serialize(requestBody);
        using var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("/v1/messages", httpContent);
        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(responseJson);

        return doc.RootElement
            .GetProperty("content")[0]
            .GetProperty("text")
            .GetString() ?? string.Empty;
    }
}
