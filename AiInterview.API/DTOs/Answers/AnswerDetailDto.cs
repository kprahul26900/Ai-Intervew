namespace AiInterview.API.DTOs.Answers;

public class AnswerDetailDto
{
    public Guid Id { get; set; }
    public string AnswerText { get; set; } = string.Empty;
    public int Score { get; set; }
    public string Feedback { get; set; } = string.Empty;
    public List<string> Strengths { get; set; } = new();
    public List<string> Weaknesses { get; set; } = new();
    public List<string> Improvements { get; set; } = new();
    public DateTime AnsweredAt { get; set; }
}
