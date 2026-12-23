namespace MiniJira.Api;

public record RegisterRequest(string Name, string Email, string Password);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string AccessToken, DateTime ExpiresAtUtc, UserResponse User);
public record CurrentUserResponse(Guid Id, string Name, string Email, string Role);