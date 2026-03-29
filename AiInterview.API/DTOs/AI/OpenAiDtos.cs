namespace AiInterview.API.DTOs.AI;

public class OpenAiRequest
{
    public string Model { get; set; } = string.Empty;
    public List<OpenAiMessage> Messages { get; set; } = new();
    public double Temperature { get; set; } = 0.7;
    public int MaxTokens { get; set; } = 1024;
}

public class OpenAiMessage
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}

public class OpenAiResponse
{
    public List<OpenAiChoice> Choices { get; set; } = new();
}

public class OpenAiChoice
{
    public OpenAiMessage Message { get; set; } = new();
}

public class EvaluationResponseDto
{
    public int Score { get; set; }
    public string Feedback { get; set; } = string.Empty;
}
