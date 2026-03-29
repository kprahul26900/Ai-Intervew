namespace AiInterview.API.Entities;

public class Answer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid QuestionId { get; set; }
    public string AnswerText { get; set; } = string.Empty;
    public int Score { get; set; }
    public string Feedback { get; set; } = string.Empty;
    public string Strengths { get; set; } = "[]";
    public string Weaknesses { get; set; } = "[]";
    public string Improvements { get; set; } = "[]";
    public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;

    public Question Question { get; set; } = null!;
}
