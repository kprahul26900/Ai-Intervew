using AiInterview.API.Entities;

namespace AiInterview.API.Interfaces.Repositories;

public interface IQuestionRepository
{
    Task<Question?> GetByIdAsync(Guid id);
    Task<Question?> GetByIdWithAnswerAsync(Guid id);
    Task<List<Question>> GetByInterviewIdAsync(Guid interviewId);
    Task CreateRangeAsync(IEnumerable<Question> questions);
}
