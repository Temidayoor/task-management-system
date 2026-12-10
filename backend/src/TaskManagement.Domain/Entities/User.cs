using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; private set; }

    private User()
    {
    }

    public static User Create(string fullName, string normalizedEmail, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(fullName) || fullName.Length > 150)
        {
            throw new DomainValidationException("Full name is required and must be at most 150 characters.");
        }

        if (string.IsNullOrWhiteSpace(normalizedEmail))
        {
            throw new DomainValidationException("Email is required.");
        }

        return new User
        {
            Id = Guid.NewGuid(),
            FullName = fullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = passwordHash,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };
    }

    public void SetPasswordHash(string passwordHash)
    {
        PasswordHash = passwordHash;
    }
}
