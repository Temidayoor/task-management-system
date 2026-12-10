using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Exceptions;
using Xunit;

namespace TaskManagement.UnitTests.Domain;

public class UserTests
{
    [Fact]
    public void Create_WithValidData_Succeeds()
    {
        var user = User.Create("Jane Doe", "jane@example.com", "hashed-password");

        Assert.Equal("Jane Doe", user.FullName);
        Assert.Equal("jane@example.com", user.Email);
        Assert.NotEqual(Guid.Empty, user.Id);
    }

    [Fact]
    public void Create_WithEmptyFullName_ThrowsDomainValidationException()
    {
        Assert.Throws<DomainValidationException>(() => User.Create(" ", "jane@example.com", "hash"));
    }

    [Fact]
    public void Create_WithTooLongFullName_ThrowsDomainValidationException()
    {
        var longName = new string('a', 151);
        Assert.Throws<DomainValidationException>(() => User.Create(longName, "jane@example.com", "hash"));
    }
}
