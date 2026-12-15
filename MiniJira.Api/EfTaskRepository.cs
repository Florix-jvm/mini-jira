using Microsoft.EntityFrameworkCore;

namespace MiniJira.Api;

public class EfTaskRepository : ITaskRepository
{
    private readonly AppDbContext _dbContext;

    public EfTaskRepository(AppDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        _dbContext = dbContext;
    }

    public async Task AddAsync(WorkItem task, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(task); 
        _dbContext.WorkItems.Add(task);
        await _dbContext.SaveChangesAsync(ct);
        
        await _dbContext.Entry(task).Reference(t => t.Project).LoadAsync(ct);
        if(task.AssigneeId.HasValue){
            await _dbContext.Entry(task).Reference(t => t.Assignee).LoadAsync(ct);}
    }

    public async Task<IReadOnlyList<WorkItem>> GetAllAsync(CancellationToken ct = default)
    {
        return await _dbContext.WorkItems.Include(t => t.Project)
            .Include(t => t.Assignee).AsNoTracking().ToListAsync(ct);
    }

    public async Task<IReadOnlyList<WorkItem>> GetActiveByPriorityAsync(CancellationToken ct = default)
    {
        return await _dbContext
            .WorkItems
            .Include(t => t.Project)
            .Include(t => t.Assignee)
            .AsNoTracking()
            .Where(t => !t.IsDone)
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<bool> UpdateAsync(WorkItem task, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(task);
        var existing = await _dbContext.WorkItems.FindAsync([task.Id], ct);
        if (existing is null)
        {
            return false;
        }
        
        _dbContext.Entry(existing).CurrentValues.SetValues(task);
        await _dbContext.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> RemoveAsync(Guid id, CancellationToken ct = default)
    {
        var existing = await _dbContext.WorkItems.FindAsync([id], ct);
        if (existing is null)
        {
            return false;
        }
        
        _dbContext.WorkItems.Remove(existing);
        await _dbContext.SaveChangesAsync(ct);
        return true;
    }

    public async Task<WorkItem?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _dbContext.WorkItems.Include(t => t.Project)
            .Include(t => t.Assignee)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, ct);
    }
}