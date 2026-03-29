namespace AiInterview.API.Interfaces.Services;

public interface IAIService
{
    Task<List<string>> GenerateQuestionsAsync(string role, string level, int count);
    Task<(int Score, string Feedback)> EvaluateAnswerAsync(string question, string answer);
}
