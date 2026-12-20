using FluentValidation;

namespace MiniJira.Api.Validators;

public class TaskQueryValidator : AbstractValidator<TaskQuery>
{
    public TaskQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page must be greater than or equal to 1");
        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("PageSize must be between 1 and 100");
        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("Priority must be one of the following: Low, Medium, High")
            .When(x => x.Priority.HasValue);
        RuleFor(x => x.ProjectId)
            .NotEqual(Guid.Empty).WithMessage("Project Id is required")
            .When(x => x.ProjectId.HasValue);
        RuleFor(x => x.AssigneeId)
            .NotEqual(Guid.Empty).WithMessage("AssigneeId is required")
            .When(x => x.AssigneeId.HasValue);
        RuleFor(x => x.Search)
            .MaximumLength(100).WithMessage("Search must not exceed 100 characters")
            .When(x => x.Search is not null);
    }
}