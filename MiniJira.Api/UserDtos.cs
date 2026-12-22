namespace MiniJira.Api;

public record CreateUserRequest(string Name, string Email);

public record UserResponse(Guid Id, string Name, string Email, UserRole Role, DateTime CreatedAt)
{
    public static UserResponse FromEntity(User user) => new(
        user.Id,
        user.Name,
        user.Email,
        user.Role,
        user.CreatedAt
    );
};

//00592b6b-974b-4c98-984c-ca1f5ad1a648 projectId
//81ebd22b-b28a-4ab5-982a-e6bf73cae534 userId
//8950da78-8a48-47a4-8e49-7c59e1560e06 taskId1