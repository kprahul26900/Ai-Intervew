using AiInterview.API.Data;
using AiInterview.API.Entities;
using AiInterview.API.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AiInterview.API.Repositories;

public class QuestionRepository : IQuestionRepository
{
    private readonly AppDbContext _context;

    public QuestionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Question?> GetByIdAsync(Guid id) =>
        await _context.Questions.FindAsync(id);

    public async Task<Question?> GetByIdWithAnswerAsync(Guid id) =>
        await _context.Questions
            .Include(q => q.Answer)
            .FirstOrDefaultAsync(q => q.Id == id);

    public async Task<List<Question>> GetByInterviewIdAsync(Guid interviewId) =>
        await _context.Questions
            .Include(q => q.Answer)
            .Where(q => q.InterviewId == interviewId)
            .OrderBy(q => q.OrderIndex)
            .ToListAsync();

    public async Task CreateRangeAsync(IEnumerable<Question> questions)
    {
        _context.Questions.AddRange(questions);
        await _context.SaveChangesAsync();
    }
}
