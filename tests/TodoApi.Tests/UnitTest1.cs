using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using TodoApi.Models;

namespace TodoApi.Tests;

public class TodoApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public TodoApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetTodos_ReturnsEmptyList()
    {
        var response = await _client.GetAsync("/api/todos");
        response.EnsureSuccessStatusCode();

        var todos = await response.Content.ReadFromJsonAsync<List<Todo>>();
        Assert.NotNull(todos);
    }

    [Fact]
    public async Task CreateTodo_ReturnsCreated()
    {
        var newTodo = new Todo { Title = "テスト用タスク", Description = "説明文" };
        var response = await _client.PostAsJsonAsync("/api/todos", newTodo);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<Todo>();
        Assert.NotNull(created);
        Assert.Equal("テスト用タスク", created.Title);
        Assert.False(created.IsCompleted);
    }

    [Fact]
    public async Task GetTodoById_NotFound()
    {
        var response = await _client.GetAsync("/api/todos/9999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateTodo_WithDueDate_ReturnsDueDate()
    {
        var dueDate = new DateTimeOffset(2026, 12, 31, 23, 59, 59, TimeSpan.Zero);
        var newTodo = new Todo { Title = "期限付きタスク", DueDate = dueDate };
        var response = await _client.PostAsJsonAsync("/api/todos", newTodo);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<Todo>();
        Assert.NotNull(created);
        Assert.Equal(dueDate, created.DueDate);
    }

    [Fact]
    public async Task CreateTodo_WithoutDueDate_ReturnsNullDueDate()
    {
        var newTodo = new Todo { Title = "期限なしタスク" };
        var response = await _client.PostAsJsonAsync("/api/todos", newTodo);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<Todo>();
        Assert.NotNull(created);
        Assert.Null(created.DueDate);
    }

    [Fact]
    public async Task UpdateTodo_DueDateIsUpdated()
    {
        var newTodo = new Todo { Title = "更新テスト用タスク" };
        var createResponse = await _client.PostAsJsonAsync("/api/todos", newTodo);
        var created = await createResponse.Content.ReadFromJsonAsync<Todo>();
        Assert.NotNull(created);

        var dueDate = new DateTimeOffset(2026, 6, 15, 12, 0, 0, TimeSpan.FromHours(9));
        created.DueDate = dueDate;
        var updateResponse = await _client.PutAsJsonAsync($"/api/todos/{created.Id}", created);

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var updated = await updateResponse.Content.ReadFromJsonAsync<Todo>();
        Assert.NotNull(updated);
        Assert.Equal(dueDate, updated.DueDate);
    }
}
