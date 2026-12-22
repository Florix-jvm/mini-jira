using System.Net.Mail;

namespace MiniJira.Api;

public class User
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public string PasswordHash { get; private set; } = null!;
    public UserRole Role { get; private set; }
    private User() { }

    private readonly List<WorkItem> _assignedTasks = [];
    public IReadOnlyCollection<WorkItem> AssignedTasks => _assignedTasks.AsReadOnly();

    public User(string name, string email, string passwordHash, UserRole role = UserRole.User)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

        if (!Enum.IsDefined(role))
        {
            throw new ArgumentException("Invalid role", nameof(role));
        }
        
        var normalizedEmail = email.ToLowerInvariant().Trim();
        if (!MailAddress.TryCreate(normalizedEmail, out _))
        {
            throw new ArgumentException("Invalid email", nameof(email));
        }
        Id = Guid.NewGuid();
        Name = name.Trim();
        Email = normalizedEmail;
        PasswordHash = passwordHash;
        Role = role;
        CreatedAt = DateTime.UtcNow;
    }
}