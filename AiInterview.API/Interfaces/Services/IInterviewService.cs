using AiInterview.API.DTOs.Answers;
using AiInterview.API.DTOs.Interviews;

namespace AiInterview.API.Interfaces.Services;

public interface IInterviewService
{
    Task<InterviewDetailDto> CreateInterviewAsync(Guid userId, CreateInterviewRequestDto request);
    Task<InterviewDetailDto> GetInterviewAsync(Guid interviewId, Guid userId);
    Task<List<InterviewSummaryDto>> GetUserInterviewsAsync(Guid userId);
    Task<AnswerDetailDto> SubmitAnswerAsync(Guid interviewId, Guid userId, SubmitAnswerRequestDto request);
    Task<InterviewDetailDto> CompleteInterviewAsync(Guid interviewId, Guid userId);
}
