namespace TaskManagement.Application.DTOs.Auth;

public record AuthResponse(string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc, string RefreshToken);
