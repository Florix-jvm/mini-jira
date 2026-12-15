namespace MiniJira.Api;

public record CreateProjectRequest(string Name,string? Description = null);

public record ProjectResponse(Guid Id, string Name, string? Description, DateTime CreatedAt)
{
    public static ProjectResponse FromEntity(Project project) => new(
        project.Id,
        project.Name,
        project.Description,
        project.CreatedAt
    );
};
