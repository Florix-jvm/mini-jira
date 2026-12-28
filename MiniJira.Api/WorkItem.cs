using System.Text.Json.Serialization;

namespace MiniJira.Api;

public class WorkItem
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = null!;
    public TaskPriority Priority { get; private set; }
    public bool IsDone { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public Guid ProjectId { get; private set; }
    public Project Project { get; private set; } = null!;
    public Guid? AssigneeId { get; private set; } 
    public User? Assignee { get; private set; }

    private WorkItem() {}
    public WorkItem(string title, TaskPriority priority, Guid projectId, Guid? assigneeId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        if (!Enum.IsDefined(priority))
        {
            throw new ArgumentOutOfRangeException(nameof(priority));
        }

        if (projectId == Guid.Empty)
        {
            throw new ArgumentException("Project cannot be empty.",nameof(projectId));
        }

        if (assigneeId == Guid.Empty)
        {
            throw new ArgumentException("AssigneeId cannot be empty.", nameof(assigneeId));
        }
        
        Id = Guid.NewGuid();
        Title = title.Trim();
        Priority = priority;
        IsDone = false;
        CreatedAt = DateTime.UtcNow;
        ProjectId = projectId;
        AssigneeId = assigneeId;
    }

    public void MarkAsDone()
    {
        if (IsDone)
        {
            throw new InvalidOperationException("Work item is already done");
        }
        IsDone = true;
    }
}