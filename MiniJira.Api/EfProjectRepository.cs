using Microsoft.EntityFrameworkCore;

namespace MiniJira.Api;

public class EfProjectRepository : IProjectRepository
{
    private readonly AppDbContext _dbContext;

    public EfProjectRepository(AppDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        _dbContext = dbContext;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken ct = default)
    {
        return await  _dbContext.Projects.AnyAsync(p => p.Id == id, ct);
    }

    public async Task AddAsync(Project project, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(project);
        _dbContext.Projects.Add(project);
        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Project>> GetAllAsync(CancellationToken ct = default)
    {
        return await  _dbContext.Projects.AsNoTracking().ToListAsync(ct);
    }
}