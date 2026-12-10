using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Options;
using TaskManagement.Domain.Entities;
using TaskManagement.Infrastructure.Auth;
using Xunit;

namespace TaskManagement.UnitTests.Auth;

public class JwtTokenGeneratorTests
{
    private readonly JwtTokenGenerator _generator;

    public JwtTokenGeneratorTests()
    {
        var settings = new JwtSettings
        {
            Issuer = "TestIssuer",
            Audience = "TestAudience",
            SigningKey = "TEST_ONLY_SIGNING_KEY_NOT_FOR_PRODUCTION_USE_32CHARS",
            AccessTokenMinutes = 15
        };

        _generator = new JwtTokenGenerator(Options.Create(settings));
    }

    [Fact]
    public void GenerateAccessToken_ProducesTokenWithUserClaims()
    {
        var user = User.Create("Jane Doe", "jane@example.com", "hash");

        var (token, expiresAtUtc) = _generator.GenerateAccessToken(user);

        var handler = new JwtSecurityTokenHandler();
        var parsedToken = handler.ReadJwtToken(token);

        Assert.Equal("TestIssuer", parsedToken.Issuer);
        Assert.Contains(parsedToken.Audiences, a => a == "TestAudience");
        Assert.Contains(parsedToken.Claims, c => c.Value == user.Id.ToString());
        Assert.True(expiresAtUtc > DateTimeOffset.UtcNow);
    }

    [Fact]
    public void GenerateAccessToken_ExpiresAfterConfiguredMinutes()
    {
        var user = User.Create("Jane Doe", "jane@example.com", "hash");
        var before = DateTimeOffset.UtcNow;

        var (_, expiresAtUtc) = _generator.GenerateAccessToken(user);

        Assert.True(expiresAtUtc <= before.AddMinutes(15).AddSeconds(5));
    }
}
