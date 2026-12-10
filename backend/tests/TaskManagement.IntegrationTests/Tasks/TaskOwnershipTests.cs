using System.Net;
using System.Net.Http.Json;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Domain.Enums;
using TaskManagement.IntegrationTests.Common;
using Xunit;

namespace TaskManagement.IntegrationTests.Tasks;

public class TaskOwnershipTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public TaskOwnershipTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task UserB_CannotReadUserAsTask_ReturnsNotFound()
    {
        var clientA = _factory.CreateClient();
        await TestAuthHelper.RegisterAndAuthenticateAsync(clientA);

        var createResponse = await clientA.PostAsJsonAsync("/api/tasks", new CreateTaskRequest(
            "User A Task", null, DateTimeOffset.UtcNow.AddDays(1), TaskPriority.Medium));
        var task = await createResponse.Content.ReadFromJsonAsync<TaskResponse>(TestJsonOptions.Default);

        var clientB = _factory.CreateClient();
        await TestAuthHelper.RegisterAndAuthenticateAsync(clientB);

        var response = await clientB.GetAsync($"/api/tasks/{task!.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserB_CannotUpdateUserAsTask_ReturnsNotFound()
    {
        var clientA = _factory.CreateClient();
        await TestAuthHelper.RegisterAndAuthenticateAsync(clientA);

        var createResponse = await clientA.PostAsJsonAsync("/api/tasks", new CreateTaskRequest(
            "User A Task", null, DateTimeOffset.UtcNow.AddDays(1), TaskPriority.Medium));
        var task = await createResponse.Content.ReadFromJsonAsync<TaskResponse>(TestJsonOptions.Default);

        var clientB = _factory.CreateClient();
        await TestAuthHelper.RegisterAndAuthenticateAsync(clientB);

        var response = await clientB.PutAsJsonAsync($"/api/tasks/{task!.Id}", new UpdateTaskRequest(
            "Hijacked", null, DateTimeOffset.UtcNow.AddDays(2), TaskPriority.Low, TaskItemStatus.Pending, task.RowVersion));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserB_CannotDeleteUserAsTask_ReturnsNotFound()
    {
        var clientA = _factory.CreateClient();
        await TestAuthHelper.RegisterAndAuthenticateAsync(clientA);

        var createResponse = await clientA.PostAsJsonAsync("/api/tasks", new CreateTaskRequest(
            "User A Task", null, DateTimeOffset.UtcNow.AddDays(1), TaskPriority.Medium));
        var task = await createResponse.Content.ReadFromJsonAsync<TaskResponse>(TestJsonOptions.Default);

        var clientB = _factory.CreateClient();
        await TestAuthHelper.RegisterAndAuthenticateAsync(clientB);

        var response = await clientB.DeleteAsync($"/api/tasks/{task!.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserB_ListDoesNotIncludeUserAsTasks()
    {
        var clientA = _factory.CreateClient();
        await TestAuthHelper.RegisterAndAuthenticateAsync(clientA);
        await clientA.PostAsJsonAsync("/api/tasks", new CreateTaskRequest(
            "User A Only", null, DateTimeOffset.UtcNow.AddDays(1), TaskPriority.Medium));

        var clientB = _factory.CreateClient();
        await TestAuthHelper.RegisterAndAuthenticateAsync(clientB);

        var response = await clientB.GetAsync("/api/tasks");
        var result = await response.Content.ReadFromJsonAsync<PagedResult<TaskResponse>>(TestJsonOptions.Default);

        Assert.Equal(0, result!.TotalCount);
    }

    [Fact]
    public async Task GetTasks_WithoutAuthentication_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/tasks");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
