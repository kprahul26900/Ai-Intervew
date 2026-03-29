namespace AiInterview.API.DTOs.Dashboard;

public class ScoreTrendDto
{
    public Guid InterviewId { get; set; }
    public string Role { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public double AverageScore { get; set; }
}
