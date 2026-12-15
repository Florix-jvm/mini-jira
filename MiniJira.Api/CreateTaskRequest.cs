namespace MiniJira.Api;

public record CreateTaskRequest(string Title, TaskPriority Priority);