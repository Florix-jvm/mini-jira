namespace MiniJira.Api;

public class TaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IUserRepository _userRepository;
    private readonly IProjectRepository _projectRepository;

    public TaskService(ITaskRepository repository, IUserRepository userRepository, IProjectRepository projectRepository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(userRepository);
        ArgumentNullException.ThrowIfNull(projectRepository);
        _projectRepository = projectRepository;
        _userRepository = userRepository;
        _taskRepository = repository;
    }
    
    

    public async Task<TaskResponse> AddTaskAsync(string title, TaskPriority priority, Guid projectId,
        Guid? assigneeId = null , CancellationToken ct = default)
    {
        var task = new WorkItem(title, priority, projectId, assigneeId );
        
        if (assigneeId.HasValue && !await _userRepository.ExistsAsync(assigneeId, ct))
        {
            throw new KeyNotFoundException("User not found");
        }

        if (!await _projectRepository.ExistsAsync(projectId, ct))
        {
            throw new KeyNotFoundException("Project not found");
        }
        
        await _taskRepository.AddAsync(task, ct);
        return TaskResponse.FromEntity(task);
    }

    public async Task<IReadOnlyList<TaskResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var tasks = await _taskRepository.GetAllAsync(ct);
        return tasks.Select(TaskResponse.FromEntity).ToList();
    }

    public async Task CompleteTaskAsync(
        Guid id,
        Guid currentUserId,
        bool isAdmin,
        CancellationToken ct = default)
    {
        var task = await _taskRepository.GetByIdAsync(id, ct);
        if (task is null)
        {
            throw new KeyNotFoundException($"Task with id {id} was not found.");
        }

        if (!isAdmin && task.AssigneeId != currentUserId)
        {
            throw new ForbiddenException("Only the assigned user or an admin can complete this task.");
        }

        task.MarkAsDone();
        await _taskRepository.UpdateAsync(task, ct);
    }

    public async Task<TaskResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var task = await _taskRepository.GetByIdAsync(id, ct);
        return task is null ? null : TaskResponse.FromEntity(task);
    }

    public async Task<bool> RemoveTaskAsync(Guid id, CancellationToken ct = default)
    {
       return await _taskRepository.RemoveAsync(id, ct);
    }

    public async Task<IReadOnlyList<TaskResponse>> GetActiveByPriorityAsync(CancellationToken ct = default)
    {
        var tasks = await _taskRepository.GetActiveByPriorityAsync(ct);
        return tasks.Select(TaskResponse.FromEntity).ToList();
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

    public async Task<PagedResult<TaskResponse>> GetPagedAsync(TaskQuery query, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var pagedTasks = await _taskRepository.GetPagedAsync(query, ct);
        var items = pagedTasks.Items.Select(TaskResponse.FromEntity).ToList();

        return new PagedResult<TaskResponse>(
            items,
            pagedTasks.TotalCount,
            pagedTasks.Page,
            pagedTasks.PageSize
        );
    }
}