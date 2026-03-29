namespace AiInterview.API.DTOs.Interviews;

public class InterviewSummaryDto
{
    public Guid Id { get; set; }
    public string Role { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public bool IsCompleted { get; set; }
    public int TotalQuestions { get; set; }
    public int AnsweredQuestions { get; set; }
    public double? AverageScore { get; set; }
}
