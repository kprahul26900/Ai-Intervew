using AiInterview.API.Entities;

namespace AiInterview.API.Interfaces.Repositories;

public interface IInterviewRepository
{
    Task<Interview?> GetByIdAsync(Guid id);
    Task<Interview?> GetByIdWithDetailsAsync(Guid id);
    Task<List<Interview>> GetByUserIdAsync(Guid userId);
    Task<Interview> CreateAsync(Interview interview);
    Task<Interview> UpdateAsync(Interview interview);
}
