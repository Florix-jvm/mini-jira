namespace MiniJira.Api;

public interface ITaskRepository
{
    Task AddAsync(WorkItem item, CancellationToken ct = default);
    Task<IReadOnlyList<WorkItem>> GetAllAsync(CancellationToken ct = default);
    Task<bool> UpdateAsync(WorkItem item, CancellationToken ct = default);
    Task<bool> RemoveAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<WorkItem>> GetActiveByPriorityAsync(CancellationToken ct = default);
    Task<WorkItem?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<WorkItem>> GetPagedAsync(TaskQuery query, CancellationToken ct = default);
}