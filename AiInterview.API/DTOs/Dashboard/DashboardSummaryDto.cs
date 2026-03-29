using AiInterview.API.DTOs.Interviews;

namespace AiInterview.API.DTOs.Dashboard;

public class DashboardSummaryDto
{
    public int TotalInterviews { get; set; }
    public int CompletedInterviews { get; set; }
    public double AverageScore { get; set; }
    public double BestScore { get; set; }
    public List<InterviewSummaryDto> RecentInterviews { get; set; } = new();
    public List<ScoreTrendDto> ScoreTrend { get; set; } = new();
}
