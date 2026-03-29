using AiInterview.API.Data;
using AiInterview.API.Entities;
using AiInterview.API.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AiInterview.API.Repositories;

public class AnswerRepository : IAnswerRepository
{
    private readonly AppDbContext _context;

    public AnswerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Answer?> GetByQuestionIdAsync(Guid questionId) =>
        await _context.Answers.FirstOrDefaultAsync(a => a.QuestionId == questionId);

    public async Task<Answer> CreateAsync(Answer answer)
    {
        _context.Answers.Add(answer);
        await _context.SaveChangesAsync();
        return answer;
    }

    public async Task<List<Answer>> GetByInterviewIdAsync(Guid interviewId) =>
        await _context.Answers
            .Include(a => a.Question)
            .Where(a => a.Question.InterviewId == interviewId)
            .ToListAsync();
}
