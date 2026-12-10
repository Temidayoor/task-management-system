using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Interfaces;

public enum PasswordVerifyResult
{
    Failed,
    Success,
    SuccessRehashNeeded
}

public interface IPasswordHasher
{
    string Hash(User user, string password);
    PasswordVerifyResult Verify(User user, string providedPassword);
}
