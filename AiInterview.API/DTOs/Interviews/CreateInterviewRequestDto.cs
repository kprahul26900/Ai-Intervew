namespace AiInterview.API.DTOs.Interviews;

public class CreateInterviewRequestDto
{
    public string Role { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public int QuestionCount { get; set; } = 5;
}
