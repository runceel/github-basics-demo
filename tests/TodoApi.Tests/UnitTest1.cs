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
}
