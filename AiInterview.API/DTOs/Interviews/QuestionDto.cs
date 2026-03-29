using AiInterview.API.DTOs.Answers;

namespace AiInterview.API.DTOs.Interviews;

public class QuestionDto
{
    public Guid Id { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public int OrderIndex { get; set; }
    public AnswerDetailDto? Answer { get; set; }
}
