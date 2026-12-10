using System.Net.Http.Headers;
using System.Net.Http.Json;
using TaskManagement.Application.DTOs.Auth;

namespace TaskManagement.IntegrationTests.Common;

public static class TestAuthHelper
{
    public static async Task<(HttpClient Client, AuthResponse Tokens)> RegisterAndAuthenticateAsync(
        HttpClient client, string? email = null)
    {
        var request = new RegisterRequest(
            "Test User",
            email ?? $"{Guid.NewGuid():N}@example.com",
            "Password123!");

        var response = await client.PostAsJsonAsync("/api/auth/register", request);
        response.EnsureSuccessStatusCode();

        var tokens = await response.Content.ReadFromJsonAsync<AuthResponse>(TestJsonOptions.Default)
            ?? throw new InvalidOperationException("Registration did not return tokens.");

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);

        return (client, tokens);
    }
}
