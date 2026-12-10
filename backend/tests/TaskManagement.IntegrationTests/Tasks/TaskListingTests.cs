using System.Net.Http.Json;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Domain.Enums;
using TaskManagement.IntegrationTests.Common;
using Xunit;

namespace TaskManagement.IntegrationTests.Tasks;

public class TaskListingTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public TaskListingTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetTasks_FiltersByStatus()
    {
        var client = _factory.CreateClient();
        await TestAuthHelper.RegisterAndAuthenticateAsync(client);

        await client.PostAsJsonAsync("/api/tasks", new CreateTaskRequest(
            "Pending task", null, DateTimeOffset.UtcNow.AddDays(1), TaskPriority.Low));
        var createResponse = await client.PostAsJsonAsync("/api/tasks", new CreateTaskRequest(
            "In progress task", null, DateTimeOffset.UtcNow.AddDays(1), TaskPriority.Low));
        var created = await createResponse.Content.ReadFromJsonAsync<TaskResponse>(TestJsonOptions.Default);

        await client.PutAsJsonAsync($"/api/tasks/{created!.Id}", new UpdateTaskRequest(
            created.Title, created.Description, created.DueDateUtc, created.Priority, TaskItemStatus.InProgress, created.RowVersion));

        var response = await client.GetAsync("/api/tasks?status=InProgress");
        var result = await response.Content.ReadFromJsonAsync<PagedResult<TaskResponse>>(TestJsonOptions.Default);

        Assert.Equal(1, result!.TotalCount);
        Assert.All(result.Items, t => Assert.Equal(TaskItemStatus.InProgress, t.Status));
    }

    [Fact]
    public async Task GetTasks_SearchesByTitleCaseInsensitive()
    {
        var client = _factory.CreateClient();
        await TestAuthHelper.RegisterAndAuthenticateAsync(client);

        await client.PostAsJsonAsync("/api/tasks", new CreateTaskRequest(
            "Prepare quarterly report", null, DateTimeOffset.UtcNow.AddDays(1), TaskPriority.Low));
        await client.PostAsJsonAsync("/api/tasks", new CreateTaskRequest(
            "Unrelated task", null, DateTimeOffset.UtcNow.AddDays(1), TaskPriority.Low));

        var response = await client.GetAsync("/api/tasks?search=QUARTERLY");
        var result = await response.Content.ReadFromJsonAsync<PagedResult<TaskResponse>>(TestJsonOptions.Default);

        Assert.Equal(1, result!.TotalCount);
    }

    [Fact]
    public async Task GetTasks_PaginatesResults()
    {
        var client = _factory.CreateClient();
        await TestAuthHelper.RegisterAndAuthenticateAsync(client);

        for (var i = 0; i < 5; i++)
        {
            await client.PostAsJsonAsync("/api/tasks", new CreateTaskRequest(
                $"Task {i}", null, DateTimeOffset.UtcNow.AddDays(1), TaskPriority.Low));
        }

        var response = await client.GetAsync("/api/tasks?page=1&pageSize=2");
        var result = await response.Content.ReadFromJsonAsync<PagedResult<TaskResponse>>(TestJsonOptions.Default);

        Assert.Equal(5, result!.TotalCount);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(3, result.TotalPages);
    }

    [Fact]
    public async Task GetSummary_ReflectsOverdueTasks()
    {
        var client = _factory.CreateClient();
        await TestAuthHelper.RegisterAndAuthenticateAsync(client);

        var createResponse = await client.PostAsJsonAsync("/api/tasks", new CreateTaskRequest(
            "Soon overdue", null, DateTimeOffset.UtcNow.AddSeconds(2), TaskPriority.Low));
        var created = await createResponse.Content.ReadFromJsonAsync<TaskResponse>(TestJsonOptions.Default);

        await Task.Delay(TimeSpan.FromSeconds(3));

        var response = await client.GetAsync("/api/tasks/summary");
        var summary = await response.Content.ReadFromJsonAsync<TaskSummaryResponse>(TestJsonOptions.Default);

        Assert.Equal(1, summary!.Overdue);
        Assert.Equal(1, summary.Total);
        Assert.NotNull(created);
    }
}
