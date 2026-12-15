namespace MiniJira.Api;

public record TaskResponse(
    Guid Id,
    string Title,
    TaskPriority Priority,
    bool IsDone,
    DateTime CreatedAt,
    Guid ProjectId,
    string ProjectName,
    Guid? AssigneeId,
    string? AssigneeName)
{
    public static TaskResponse FromEntity(WorkItem task) => new(
        task.Id,
        task.Title,
        task.Priority,
        task.IsDone,
        task.CreatedAt,
        task.ProjectId,
        task.Project.Name,
        task.AssigneeId,
        task.Assignee?.Name);
};

