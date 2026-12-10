using FluentValidation;
using TaskManagement.Application.DTOs.Tasks;

namespace TaskManagement.Application.Validators;

public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.DueDateUtc).GreaterThanOrEqualTo(DateTimeOffset.UtcNow).WithMessage("Due date cannot be in the past.");
        RuleFor(x => x.Priority).IsInEnum();
    }
}
