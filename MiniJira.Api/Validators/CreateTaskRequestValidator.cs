using FluentValidation;

namespace MiniJira.Api.Validators;

public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters");

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("Invalid task priority");

        RuleFor(x => x.ProjectId)
            .NotEmpty().WithMessage("Project ID is required");

        RuleFor(x => x.AssigneeId)
            .NotEqual(Guid.Empty).WithMessage("Assignee ID cannot be empty GUID")
            .When(x => x.AssigneeId.HasValue);
    }   
}