namespace MiniJira.Api;

public class Project
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    private Project() { }

    private readonly List<WorkItem> _tasks = [];
    public IReadOnlyCollection<WorkItem> Tasks => _tasks.AsReadOnly();
    
    public Project(string name, string? description = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        
        Id = Guid.NewGuid();
        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        CreatedAt = DateTime.UtcNow;
    }
}