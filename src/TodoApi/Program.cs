using TodoApi.Models;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// In-Memory データストア
var todos = new List<Todo>();
var nextId = 1;

// GET /api/todos — 一覧取得
app.MapGet("/api/todos", () => todos);

// GET /api/todos/{id} — 詳細取得
app.MapGet("/api/todos/{id}", (int id) =>
{
    var todo = todos.FirstOrDefault(t => t.Id == id);
    return todo is not null ? Results.Ok(todo) : Results.NotFound();
});

// POST /api/todos — 新規作成
app.MapPost("/api/todos", (Todo input) =>
{
    var todo = new Todo
    {
        Id = nextId++,
        Title = input.Title,
        Description = input.Description,
        IsCompleted = false,
        DueDate = input.DueDate,
        CreatedAt = DateTimeOffset.UtcNow
    };
    todos.Add(todo);
    return Results.Created($"/api/todos/{todo.Id}", todo);
});

// PUT /api/todos/{id} — 更新
app.MapPut("/api/todos/{id}", (int id, Todo input) =>
{
    var todo = todos.FirstOrDefault(t => t.Id == id);
    if (todo is null) return Results.NotFound();

    todo.Title = input.Title;
    todo.Description = input.Description;
    todo.IsCompleted = input.IsCompleted;
    todo.DueDate = input.DueDate;
    return Results.Ok(todo);
});

// DELETE /api/todos/{id} — 削除
app.MapDelete("/api/todos/{id}", (int id) =>
{
    var todo = todos.FirstOrDefault(t => t.Id == id);
    if (todo is null) return Results.NotFound();

    todos.Remove(todo);
    return Results.NoContent();
});

app.Run();

// テスト用に Program クラスを公開
public partial class Program { }
