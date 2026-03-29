using AiInterview.API.DTOs.Interviews;
using FluentValidation;

namespace AiInterview.API.Validators;

public class SubmitAnswerRequestValidator : AbstractValidator<SubmitAnswerRequestDto>
{
    public SubmitAnswerRequestValidator()
    {
        RuleFor(x => x.QuestionId)
            .NotEmpty().WithMessage("Question ID is required.");

        RuleFor(x => x.AnswerText)
            .NotEmpty().WithMessage("Answer text is required.")
            .MinimumLength(10).WithMessage("Answer must be at least 10 characters.")
            .MaximumLength(5000).WithMessage("Answer cannot exceed 5000 characters.");
    }
}
