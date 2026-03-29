namespace AiInterview.API.Configuration;

public class AiSettings
{
    public string Provider { get; set; } = "Claude";
    public string ApiKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://api.anthropic.com";
    public string Model { get; set; } = "claude-sonnet-4-6";
    public int MaxTokens { get; set; } = 1024;
    public double Temperature { get; set; } = 0.7;
}
