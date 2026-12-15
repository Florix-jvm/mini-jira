using System.Text.Json;

namespace mini_jira;

public class JsonTaskRepository : ITaskRepository
{
    private readonly string _filePath;
    public JsonTaskRepository(string filePath)
    {
        _filePath = filePath;
    }

    public async Task AddAsync(WorkItem task, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(task);
        var tasks = await ReadAllInternalAsync(ct);
        tasks.Add(task);
        await WriteAllInternalAsync(tasks, ct);
    }

    public async Task<IReadOnlyList<WorkItem>> GetAllAsync(CancellationToken ct = default)
    {
        return await ReadAllInternalAsync(ct);
    }

    public async Task<bool> UpdateAsync(WorkItem task, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(task);
        var tasks = await ReadAllInternalAsync(ct);
        var index = tasks.FindIndex(t => t.Id == task.Id);
        if (index == -1) return false;
        
        tasks[index] = task;
        await WriteAllInternalAsync(tasks, ct);
        return true;
    }

    public async Task<bool> RemoveAsync(Guid id, CancellationToken ct = default)
    {
        var tasks = await ReadAllInternalAsync(ct);
        var index = tasks.FindIndex(t => t.Id == id);
        if (index == -1) return false;
        
        tasks.RemoveAt(index);
        await WriteAllInternalAsync(tasks, ct);
        return true;
    }

    public async Task<IReadOnlyList<WorkItem>> GetActiveByPriorityAsync(CancellationToken ct = default)
    {
        var tasks = await ReadAllInternalAsync(ct);
        return tasks
            .Where(t => !t.IsDone)
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.CreatedAt)
            .ToList();
    }

    private async Task WriteAllInternalAsync(List<WorkItem> tasks, CancellationToken ct = default)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!Directory.Exists(directory))
        {
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }
        
        var json = JsonSerializer.Serialize(tasks);
        await File.WriteAllTextAsync(_filePath, json, ct);
    }

    private async Task<List<WorkItem>> ReadAllInternalAsync(CancellationToken ct = default)
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }
        var json = await File.ReadAllTextAsync(_filePath, ct);
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }
        return JsonSerializer.Deserialize<List<WorkItem>>(json) ?? [];
    }
}