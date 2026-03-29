namespace AiInterview.API.Interfaces.Services;

public interface IAiService
{
    Task<List<string>> GenerateQuestionsAsync(string role, string level, int count);
    Task<AiEvaluationResult> EvaluateAnswerAsync(string question, string answer, string role, string level);
}

public class AiEvaluationResult
{
    public int Score { get; set; }
    public string Feedback { get; set; } = string.Empty;
    public List<string> Strengths { get; set; } = new();
    public List<string> Weaknesses { get; set; } = new();
    public List<string> Improvements { get; set; } = new();
}
