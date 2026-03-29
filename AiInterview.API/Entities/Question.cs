namespace AiInterview.API.Entities;

public class Question
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid InterviewId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public int OrderIndex { get; set; }

    public Interview Interview { get; set; } = null!;
    public Answer? Answer { get; set; }
}
