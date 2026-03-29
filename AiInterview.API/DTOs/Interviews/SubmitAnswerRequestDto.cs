namespace AiInterview.API.DTOs.Interviews;

public class SubmitAnswerRequestDto
{
    public Guid QuestionId { get; set; }
    public string AnswerText { get; set; } = string.Empty;
}
