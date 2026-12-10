using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Infrastructure.Auth;
using Xunit;

namespace TaskManagement.UnitTests.Auth;

public class PasswordHasherTests
{
    private readonly PasswordHasher _hasher = new();

    [Fact]
    public void Hash_ThenVerify_WithCorrectPassword_Succeeds()
    {
        var user = User.Create("Jane Doe", "jane@example.com", "placeholder");
        var hash = _hasher.Hash(user, "CorrectPassword123!");
        user.SetPasswordHash(hash);

        var result = _hasher.Verify(user, "CorrectPassword123!");

        Assert.NotEqual(PasswordVerifyResult.Failed, result);
    }

    [Fact]
    public void Verify_WithIncorrectPassword_Fails()
    {
        var user = User.Create("Jane Doe", "jane@example.com", "placeholder");
        var hash = _hasher.Hash(user, "CorrectPassword123!");
        user.SetPasswordHash(hash);

        var result = _hasher.Verify(user, "WrongPassword123!");

        Assert.Equal(PasswordVerifyResult.Failed, result);
    }
}
