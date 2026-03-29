using AiInterview.API.Entities;

namespace AiInterview.API.Interfaces.Repositories;

public interface IAnswerRepository
{
    Task<Answer?> GetByQuestionIdAsync(Guid questionId);
    Task<Answer> CreateAsync(Answer answer);
    Task<List<Answer>> GetByInterviewIdAsync(Guid interviewId);
}
