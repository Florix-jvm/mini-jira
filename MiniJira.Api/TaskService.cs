namespace MiniJira.Api;

public class TaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _taskRepository = repository;
    }

    public async Task<WorkItem> AddTaskAsync(string title, TaskPriority priority, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(title);
        var task = new WorkItem(title, priority);
        await _taskRepository.AddAsync(task, ct);
        return task;
    }

    public async Task<IReadOnlyList<WorkItem>> GetAllAsync(CancellationToken ct = default)
    {
        var tasks = await _taskRepository.GetAllAsync(ct);
        return tasks;
    }

    public async Task CompleteTaskAsync(Guid id, CancellationToken ct = default)
    {
        var task = await _taskRepository.GetByIdAsync(id, ct);
        if (task == null)
        {
            throw new KeyNotFoundException("Task not found");
        }
        
        task.MarkAsDone();
        await _taskRepository.UpdateAsync(task, ct);
    }

    public async Task<WorkItem?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _taskRepository.GetByIdAsync(id, ct);
    }

    public async Task<bool> RemoveTaskAsync(Guid id, CancellationToken ct = default)
    {
       return await _taskRepository.RemoveAsync(id, ct);
    }

    public async Task<IReadOnlyList<WorkItem>> GetActiveByPriorityAsync(CancellationToken ct = default)
    {
        return await _taskRepository.GetActiveByPriorityAsync(ct);
    }

    public async Task<TaskStats> GetStatsAsync(CancellationToken ct = default)
    {
        var tasks = await _taskRepository.GetAllAsync(ct);
        var total = tasks.Count();
        var done = 0;
        var active = 0;
        var highPriorityActive = 0;
        foreach (var task in tasks)
        {
            if (task.IsDone)
            {
                done++;
            }
            else
            {
                active++;
                if (task.Priority == TaskPriority.High)
                {
                    highPriorityActive++;
                }
            }
        }
        return new TaskStats(total, done, active, highPriorityActive);
    }
}