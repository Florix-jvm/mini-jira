using System.Text.Json.Serialization;

namespace MiniJira.Api;

public class WorkItem
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = null!;
    public TaskPriority Priority { get; private set; }
    public bool IsDone { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private WorkItem() {}
    public WorkItem(string title, TaskPriority priority)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException(nameof(title));
        }

        if (!Enum.IsDefined(priority))
        {
            throw new ArgumentOutOfRangeException(nameof(priority));
        }
        Id = Guid.NewGuid();
        Title = title.Trim();
        Priority = priority;
        IsDone = false;
        CreatedAt = DateTime.UtcNow;
    }

    [JsonConstructor]
    public WorkItem(Guid id, string title, TaskPriority priority, bool isDone, DateTime createdAt)
    {
        Id = id;
        Title = title;
        Priority = priority;
        IsDone = isDone;
        CreatedAt = createdAt;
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