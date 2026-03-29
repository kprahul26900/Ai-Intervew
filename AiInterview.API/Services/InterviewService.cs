using System.Text.Json;
using AiInterview.API.DTOs.Answers;
using AiInterview.API.DTOs.Interviews;
using AiInterview.API.Entities;
using AiInterview.API.Interfaces.Repositories;
using AiInterview.API.Interfaces.Services;

namespace AiInterview.API.Services;

public class InterviewService : IInterviewService
{
    private readonly IInterviewRepository _interviewRepository;
    private readonly IQuestionRepository _questionRepository;
    private readonly IAnswerRepository _answerRepository;
    private readonly IAiService _aiService;

    public InterviewService(
        IInterviewRepository interviewRepository,
        IQuestionRepository questionRepository,
        IAnswerRepository answerRepository,
        IAiService aiService)
    {
        _interviewRepository = interviewRepository;
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _aiService = aiService;
    }

    public async Task<InterviewDetailDto> CreateInterviewAsync(Guid userId, CreateInterviewRequestDto request)
    {
        var interview = new Interview
        {
            UserId = userId,
            Role = request.Role,
            Level = request.Level
        };

        await _interviewRepository.CreateAsync(interview);

        var questionTexts = await _aiService.GenerateQuestionsAsync(request.Role, request.Level, request.QuestionCount);

        var questions = questionTexts.Select((text, index) => new Question
        {
            InterviewId = interview.Id,
            QuestionText = text,
            OrderIndex = index + 1
        }).ToList();

        await _questionRepository.CreateRangeAsync(questions);

        var fullInterview = await _interviewRepository.GetByIdWithDetailsAsync(interview.Id)
            ?? throw new KeyNotFoundException("Interview not found after creation.");

        return MapToDetailDto(fullInterview);
    }

    public async Task<InterviewDetailDto> GetInterviewAsync(Guid interviewId, Guid userId)
    {
        var interview = await _interviewRepository.GetByIdWithDetailsAsync(interviewId)
            ?? throw new KeyNotFoundException("Interview not found.");

        if (interview.UserId != userId)
            throw new KeyNotFoundException("Interview not found.");

        return MapToDetailDto(interview);
    }

    public async Task<List<InterviewSummaryDto>> GetUserInterviewsAsync(Guid userId)
    {
        var interviews = await _interviewRepository.GetByUserIdAsync(userId);
        return interviews.Select(MapToSummaryDto).ToList();
    }

    public async Task<AnswerDetailDto> SubmitAnswerAsync(Guid interviewId, Guid userId, SubmitAnswerRequestDto request)
    {
        var interview = await _interviewRepository.GetByIdWithDetailsAsync(interviewId)
            ?? throw new KeyNotFoundException("Interview not found.");

        if (interview.UserId != userId)
            throw new KeyNotFoundException("Interview not found.");

        var question = interview.Questions.FirstOrDefault(q => q.Id == request.QuestionId)
            ?? throw new KeyNotFoundException("Question not found in this interview.");

        if (question.Answer != null)
            throw new InvalidOperationException("This question has already been answered.");

        var evaluation = await _aiService.EvaluateAnswerAsync(
            question.QuestionText, request.AnswerText, interview.Role, interview.Level);

        var answer = new Answer
        {
            QuestionId = request.QuestionId,
            AnswerText = request.AnswerText,
            Score = evaluation.Score,
            Feedback = evaluation.Feedback,
            Strengths = JsonSerializer.Serialize(evaluation.Strengths),
            Weaknesses = JsonSerializer.Serialize(evaluation.Weaknesses),
            Improvements = JsonSerializer.Serialize(evaluation.Improvements)
        };

        await _answerRepository.CreateAsync(answer);

        return MapToAnswerDto(answer, evaluation);
    }

    public async Task<InterviewDetailDto> CompleteInterviewAsync(Guid interviewId, Guid userId)
    {
        var interview = await _interviewRepository.GetByIdWithDetailsAsync(interviewId)
            ?? throw new KeyNotFoundException("Interview not found.");

        if (interview.UserId != userId)
            throw new KeyNotFoundException("Interview not found.");

        if (interview.CompletedAt.HasValue)
            throw new InvalidOperationException("Interview is already completed.");

        interview.CompletedAt = DateTime.UtcNow;
        await _interviewRepository.UpdateAsync(interview);

        var updatedInterview = await _interviewRepository.GetByIdWithDetailsAsync(interviewId)!;
        return MapToDetailDto(updatedInterview!);
    }

    private static InterviewDetailDto MapToDetailDto(Interview interview) => new()
    {
        Id = interview.Id,
        Role = interview.Role,
        Level = interview.Level,
        CreatedAt = interview.CreatedAt,
        CompletedAt = interview.CompletedAt,
        IsCompleted = interview.CompletedAt.HasValue,
        Questions = interview.Questions.Select(MapToQuestionDto).ToList()
    };

    private static InterviewSummaryDto MapToSummaryDto(Interview interview)
    {
        var answeredQuestions = interview.Questions.Where(q => q.Answer != null).ToList();
        var avgScore = answeredQuestions.Count > 0
            ? answeredQuestions.Average(q => q.Answer!.Score)
            : (double?)null;

        return new InterviewSummaryDto
        {
            Id = interview.Id,
            Role = interview.Role,
            Level = interview.Level,
            CreatedAt = interview.CreatedAt,
            CompletedAt = interview.CompletedAt,
            IsCompleted = interview.CompletedAt.HasValue,
            TotalQuestions = interview.Questions.Count,
            AnsweredQuestions = answeredQuestions.Count,
            AverageScore = avgScore.HasValue ? Math.Round(avgScore.Value, 2) : null
        };
    }

    private static QuestionDto MapToQuestionDto(Question question) => new()
    {
        Id = question.Id,
        QuestionText = question.QuestionText,
        OrderIndex = question.OrderIndex,
        Answer = question.Answer != null ? MapToAnswerDtoFromEntity(question.Answer) : null
    };

    private static AnswerDetailDto MapToAnswerDtoFromEntity(Answer answer) => new()
    {
        Id = answer.Id,
        AnswerText = answer.AnswerText,
        Score = answer.Score,
        Feedback = answer.Feedback,
        Strengths = JsonSerializer.Deserialize<List<string>>(answer.Strengths) ?? new(),
        Weaknesses = JsonSerializer.Deserialize<List<string>>(answer.Weaknesses) ?? new(),
        Improvements = JsonSerializer.Deserialize<List<string>>(answer.Improvements) ?? new(),
        AnsweredAt = answer.AnsweredAt
    };

    private static AnswerDetailDto MapToAnswerDto(Answer answer, AiEvaluationResult evaluation) => new()
    {
        Id = answer.Id,
        AnswerText = answer.AnswerText,
        Score = answer.Score,
        Feedback = answer.Feedback,
        Strengths = evaluation.Strengths,
        Weaknesses = evaluation.Weaknesses,
        Improvements = evaluation.Improvements,
        AnsweredAt = answer.AnsweredAt
    };
}
