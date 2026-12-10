namespace TaskManagement.Application.DTOs.Auth;

public record RegisterRequest(string FullName, string Email, string Password);
