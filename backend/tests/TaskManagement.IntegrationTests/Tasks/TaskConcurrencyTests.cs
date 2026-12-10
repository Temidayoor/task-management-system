using System.Net;
using System.Net.Http.Json;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Domain.Enums;
using TaskManagement.IntegrationTests.Common;
using Xunit;

namespace TaskManagement.IntegrationTests.Tasks;

public class TaskConcurrencyTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public TaskConcurrencyTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Update_WithStaleRowVersion_ReturnsConflict()
    {
        var client = _factory.CreateClient();
        await TestAuthHelper.RegisterAndAuthenticateAsync(client);

        var createResponse = await client.PostAsJsonAsync("/api/tasks", new CreateTaskRequest(
            "Task", null, DateTimeOffset.UtcNow.AddDays(1), TaskPriority.Medium));
        var task = await createResponse.Content.ReadFromJsonAsync<TaskResponse>(TestJsonOptions.Default);

        var firstUpdate = await client.PutAsJsonAsync($"/api/tasks/{task!.Id}", new UpdateTaskRequest(
            "First update", task.Description, task.DueDateUtc, task.Priority, TaskItemStatus.InProgress, task.RowVersion));
        Assert.Equal(HttpStatusCode.OK, firstUpdate.StatusCode);

        var secondUpdate = await client.PutAsJsonAsync($"/api/tasks/{task.Id}", new UpdateTaskRequest(
            "Second update using stale version", task.Description, task.DueDateUtc, task.Priority, TaskItemStatus.Completed, task.RowVersion));

        Assert.Equal(HttpStatusCode.Conflict, secondUpdate.StatusCode);
    }

    [Fact]
    public async Task Update_WithCurrentRowVersion_Succeeds()
    {
        var client = _factory.CreateClient();
        await TestAuthHelper.RegisterAndAuthenticateAsync(client);

        var createResponse = await client.PostAsJsonAsync("/api/tasks", new CreateTaskRequest(
            "Task", null, DateTimeOffset.UtcNow.AddDays(1), TaskPriority.Medium));
        var task = await createResponse.Content.ReadFromJsonAsync<TaskResponse>(TestJsonOptions.Default);

        var response = await client.PutAsJsonAsync($"/api/tasks/{task!.Id}", new UpdateTaskRequest(
            "Updated", task.Description, task.DueDateUtc, task.Priority, TaskItemStatus.Completed, task.RowVersion));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<TaskResponse>(TestJsonOptions.Default);
        Assert.Equal(TaskItemStatus.Completed, updated!.Status);
    }
}
