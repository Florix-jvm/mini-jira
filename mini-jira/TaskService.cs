namespace mini_jira;

public class TaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _taskRepository = repository;
    }

    public async Task AddTaskAsync(string title, TaskPriority priority, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(title);
        var task = new WorkItem(title, priority);
        await _taskRepository.AddAsync(task, ct);
    }

    public async Task<IReadOnlyList<WorkItem>> GetAllAsync(CancellationToken ct = default)
    {
        var tasks = await _taskRepository.GetAllAsync(ct);
        return tasks;
    }

    public async Task<bool> CompleteTaskAsync(Guid id, CancellationToken ct = default)
    {
        var tasks = await _taskRepository.GetAllAsync(ct);
        var updTask = tasks.FirstOrDefault(t => t.Id == id);
        if (updTask is null)
        {
            throw new KeyNotFoundException("Task not found");
        }
        updTask.MarkAsDone();
        await _taskRepository.UpdateAsync(updTask, ct);
        return true;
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