namespace MiniJira.Api;

public interface IProjectRepository
{
    Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Project project, CancellationToken ct = default);
    Task<IReadOnlyList<Project>> GetAllAsync(CancellationToken ct = default);
}