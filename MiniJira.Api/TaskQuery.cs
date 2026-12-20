namespace MiniJira.Api;

public class TaskQuery
{
    public Guid? ProjectId { get; set; }
    public Guid? AssigneeId { get; set; }
    public bool? IsDone { get; set; }
    public TaskPriority? Priority { get; set; }
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}