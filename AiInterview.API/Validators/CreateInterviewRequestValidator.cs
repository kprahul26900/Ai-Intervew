using AiInterview.API.DTOs.Interviews;
using FluentValidation;

namespace AiInterview.API.Validators;

public class CreateInterviewRequestValidator : AbstractValidator<CreateInterviewRequestDto>
{
    private static readonly string[] ValidLevels = { "Junior", "Mid", "Senior", "Lead", "Principal" };

    public CreateInterviewRequestValidator()
    {
        RuleFor(x => x.Role)
            .NotEmpty().WithMessage("Role is required.")
            .MaximumLength(100).WithMessage("Role cannot exceed 100 characters.");

        RuleFor(x => x.Level)
            .NotEmpty().WithMessage("Level is required.")
            .Must(level => ValidLevels.Contains(level))
            .WithMessage($"Level must be one of: {string.Join(", ", ValidLevels)}.");

        RuleFor(x => x.QuestionCount)
            .InclusiveBetween(1, 10).WithMessage("Question count must be between 1 and 10.");
    }
}
