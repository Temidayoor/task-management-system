using System.Security.Cryptography;
using System.Text;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TaskManagement.Application.DTOs.Auth;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Services.Auth;

public class AuthService : IAuthService
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IValidator<RegisterRequest> _registerValidator;
    private readonly IValidator<LoginRequest> _loginValidator;
    private readonly TimeSpan _refreshTokenLifetime;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IApplicationDbContext dbContext,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        IValidator<RegisterRequest> registerValidator,
        IValidator<LoginRequest> loginValidator,
        TimeSpan refreshTokenLifetime,
        ILogger<AuthService> logger)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
        _refreshTokenLifetime = refreshTokenLifetime;
        _logger = logger;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        await _registerValidator.ValidateAndThrowAsync(request, cancellationToken);

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var emailExists = await _dbContext.Users.AnyAsync(u => u.Email == normalizedEmail, cancellationToken);
        if (emailExists)
        {
            _logger.LogWarning("Register rejected: email {Email} already in use.", normalizedEmail);
            throw new InvalidOperationException("An account with this email already exists.");
        }

        var user = User.Create(request.FullName, normalizedEmail, string.Empty);
        user.SetPasswordHash(_passwordHasher.Hash(user, request.Password));

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User {UserId} registered with email {Email}.", user.Id, normalizedEmail);

        return await IssueTokensAsync(user, cancellationToken);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        await _loginValidator.ValidateAndThrowAsync(request, cancellationToken);

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);

        if (user is null)
        {
            _logger.LogWarning("Login failed: no account for email {Email}.", normalizedEmail);
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var verifyResult = _passwordHasher.Verify(user, request.Password);
        if (verifyResult == PasswordVerifyResult.Failed)
        {
            _logger.LogWarning("Login failed: bad password for user {UserId}.", user.Id);
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        if (verifyResult == PasswordVerifyResult.SuccessRehashNeeded)
        {
            user.SetPasswordHash(_passwordHasher.Hash(user, request.Password));
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        _logger.LogInformation("User {UserId} logged in.", user.Id);

        return await IssueTokensAsync(user, cancellationToken);
    }

    public async Task<AuthResponse> RefreshAsync(string refreshToken, CancellationToken cancellationToken)
    {
        var tokenHash = HashToken(refreshToken);
        var existingToken = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash, cancellationToken);

        if (existingToken is null || !existingToken.IsActive)
        {
            _logger.LogWarning("Refresh rejected: token not found or inactive.");
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");
        }

        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == existingToken.UserId, cancellationToken);
        if (user is null)
        {
            _logger.LogWarning("Refresh rejected: user {UserId} for token not found.", existingToken.UserId);
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");
        }

        var response = await IssueTokensAsync(user, cancellationToken, existingToken);
        _logger.LogInformation("Refresh token rotated for user {UserId}.", user.Id);
        return response;
    }

    public async Task LogoutAsync(string refreshToken, CancellationToken cancellationToken)
    {
        var tokenHash = HashToken(refreshToken);
        var existingToken = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash, cancellationToken);

        if (existingToken is not null && existingToken.IsActive)
        {
            existingToken.Revoke();
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("User {UserId} logged out.", existingToken.UserId);
        }
    }

    private async Task<AuthResponse> IssueTokensAsync(User user, CancellationToken cancellationToken, RefreshToken? tokenToRevoke = null)
    {
        var (plainRefreshToken, refreshTokenHash) = GenerateRefreshToken();
        var newToken = RefreshToken.Create(user.Id, refreshTokenHash, DateTimeOffset.UtcNow.Add(_refreshTokenLifetime));

        tokenToRevoke?.Revoke(refreshTokenHash);

        _dbContext.RefreshTokens.Add(newToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var (accessToken, expiresAtUtc) = _jwtTokenGenerator.GenerateAccessToken(user);

        return new AuthResponse(accessToken, expiresAtUtc, plainRefreshToken);
    }

    private static (string PlainToken, string Hash) GenerateRefreshToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);
        var plainToken = Convert.ToBase64String(randomBytes);
        return (plainToken, HashToken(plainToken));
    }

    private static string HashToken(string token)
    {
        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(hashBytes);
    }
}
