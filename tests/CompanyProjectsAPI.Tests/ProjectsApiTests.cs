using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CompanyProjectsAPI.Tests;

public class ProjectsApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ProjectsApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_Health_ReturnsOkAndHealthy()
    {
        // Arrange

        // Act
        var response = await _client.GetAsync("/health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Get_AllTasks_ReturnsSuccess()
    {
        // Arrange

        // Act
        var response = await _client.GetAsync("/api/tasks/all");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Get_TaskById_ExistingId_ReturnsOkAndTask()
    {
        // Arrange
        var taskToCreate = new TaskItem(0, "Setup CI Pipeline", "To Do", "Urgent");
        var postResponse = await _client.PostAsJsonAsync("/api/tasks/create", taskToCreate);
        var createdTask = await postResponse.Content.ReadFromJsonAsync<TaskItem>();

        // Act
        var response = await _client.GetAsync($"/api/tasks/{createdTask.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var fetchedTask = await response.Content.ReadFromJsonAsync<TaskItem>();
        Assert.NotNull(fetchedTask);
        Assert.Equal(createdTask.Id, fetchedTask.Id);
        Assert.Equal(createdTask.Title, fetchedTask.Title);
        Assert.Equal(createdTask.Status, fetchedTask.Status);
        Assert.Equal(createdTask.Priority, fetchedTask.Priority);
    }

    [Fact]
    public async Task Get_TaskById_NonExistingId_ReturnsNotFound()
    {
        // Arrange
        var nonExistingId = 99999;

        // Act
        var response = await _client.GetAsync($"/api/tasks/{nonExistingId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_Task_ReturnsCreatedAndValidTask()
    {
        // Arrange
        var taskToCreate = new TaskItem(0, "Write Integration Tests", "In Progress", "High");

        // Act
        var response = await _client.PostAsJsonAsync("/api/tasks/create", taskToCreate);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var createdTask = await response.Content.ReadFromJsonAsync<TaskItem>();
        Assert.NotNull(createdTask);
        Assert.True(createdTask.Id > 0);
        Assert.Equal(taskToCreate.Title, createdTask.Title);
        Assert.Equal(taskToCreate.Status, createdTask.Status);
        Assert.Equal(taskToCreate.Priority, createdTask.Priority);
        Assert.Equal($"/api/tasks/{createdTask.Id}", response.Headers.Location.OriginalString);
    }
}