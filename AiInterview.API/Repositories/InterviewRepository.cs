using AiInterview.API.Data;
using AiInterview.API.Entities;
using AiInterview.API.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AiInterview.API.Repositories;

public class InterviewRepository : IInterviewRepository
{
    private readonly AppDbContext _context;

    public InterviewRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Interview?> GetByIdAsync(Guid id) =>
        await _context.Interviews.FindAsync(id);

    public async Task<Interview?> GetByIdWithDetailsAsync(Guid id) =>
        await _context.Interviews
            .Include(i => i.Questions.OrderBy(q => q.OrderIndex))
                .ThenInclude(q => q.Answer)
            .FirstOrDefaultAsync(i => i.Id == id);

    public async Task<List<Interview>> GetByUserIdAsync(Guid userId) =>
        await _context.Interviews
            .Include(i => i.Questions)
                .ThenInclude(q => q.Answer)
            .Where(i => i.UserId == userId)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

    public async Task<Interview> CreateAsync(Interview interview)
    {
        _context.Interviews.Add(interview);
        await _context.SaveChangesAsync();
        return interview;
    }

    public async Task<Interview> UpdateAsync(Interview interview)
    {
        _context.Interviews.Update(interview);
        await _context.SaveChangesAsync();
        return interview;
    }
}
