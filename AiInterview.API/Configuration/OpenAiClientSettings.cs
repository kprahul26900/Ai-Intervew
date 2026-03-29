namespace AiInterview.API.Configuration;

public class OpenAiClientSettings
{
    public string ApiKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://api.openai.com/v1/chat/completions";
    public string Model { get; set; } = "gpt-4o";
    public int MaxTokens { get; set; } = 1024;
    public double Temperature { get; set; } = 0.7;
}
