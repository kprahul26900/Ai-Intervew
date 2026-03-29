using AiInterview.API.DTOs.Dashboard;
using AiInterview.API.DTOs.Interviews;
using AiInterview.API.Interfaces.Repositories;
using AiInterview.API.Interfaces.Services;

namespace AiInterview.API.Services;

public class DashboardService : IDashboardService
{
    private readonly IInterviewRepository _interviewRepository;

    public DashboardService(IInterviewRepository interviewRepository)
    {
        _interviewRepository = interviewRepository;
    }

    public async Task<DashboardSummaryDto> GetDashboardAsync(Guid userId)
    {
        var interviews = await _interviewRepository.GetByUserIdAsync(userId);

        var completed = interviews.Where(i => i.CompletedAt.HasValue).ToList();

        var allAnswers = interviews
            .SelectMany(i => i.Questions)
            .Where(q => q.Answer != null)
            .Select(q => q.Answer!)
            .ToList();

        var avgScore = allAnswers.Count > 0 ? allAnswers.Average(a => a.Score) : 0;

        var interviewScores = interviews
            .Select(i =>
            {
                var answers = i.Questions.Where(q => q.Answer != null).Select(q => q.Answer!).ToList();
                return new { Interview = i, AvgScore = answers.Count > 0 ? answers.Average(a => a.Score) : 0 };
            })
            .ToList();

        var bestScore = interviewScores.Count > 0 ? interviewScores.Max(x => x.AvgScore) : 0;

        var scoreTrend = interviewScores
            .OrderBy(x => x.Interview.CreatedAt)
            .Select(x => new ScoreTrendDto
            {
                InterviewId = x.Interview.Id,
                Role = x.Interview.Role,
                Date = x.Interview.CreatedAt,
                AverageScore = Math.Round(x.AvgScore, 2)
            })
            .ToList();

        var recentInterviews = interviews
            .Take(5)
            .Select(i =>
            {
                var answeredQuestions = i.Questions.Where(q => q.Answer != null).ToList();
                var iAvg = answeredQuestions.Count > 0 ? answeredQuestions.Average(q => q.Answer!.Score) : (double?)null;

                return new InterviewSummaryDto
                {
                    Id = i.Id,
                    Role = i.Role,
                    Level = i.Level,
                    CreatedAt = i.CreatedAt,
                    CompletedAt = i.CompletedAt,
                    IsCompleted = i.CompletedAt.HasValue,
                    TotalQuestions = i.Questions.Count,
                    AnsweredQuestions = answeredQuestions.Count,
                    AverageScore = iAvg.HasValue ? Math.Round(iAvg.Value, 2) : null
                };
            })
            .ToList();

        return new DashboardSummaryDto
        {
            TotalInterviews = interviews.Count,
            CompletedInterviews = completed.Count,
            AverageScore = Math.Round(avgScore, 2),
            BestScore = Math.Round(bestScore, 2),
            RecentInterviews = recentInterviews,
            ScoreTrend = scoreTrend
        };
    }
}
