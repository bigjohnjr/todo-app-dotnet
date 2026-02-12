using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TodoDb>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TodoDb")));

var app = builder.Build();

// GET all todos
app.MapGet("/todos", async (TodoDb db) =>
    await db.Todos.ToListAsync());

// POST a new todo
app.MapPost("/todos", async (Todo todo, TodoDb db) =>
{
    todo.CreatedAt = DateTime.Now;
    db.Todos.Add(todo);
    await db.SaveChangesAsync();
    return Results.Created($"/todos/{todo.Id}", todo);
});

// PUT (update) a todo
app.MapPut("/todos/{id}", async (int id, Todo updated, TodoDb db) =>
{
    var todo = await db.Todos.FindAsync(id);
    if (todo is null) return Results.NotFound();

    todo.Title = updated.Title;
    todo.IsComplete = updated.IsComplete;
    await db.SaveChangesAsync();
    return Results.Ok(todo);
});

// DELETE a todo
app.MapDelete("/todos/{id}", async (int id, TodoDb db) =>
{
    var todo = await db.Todos.FindAsync(id);
    if (todo is null) return Results.NotFound();

    db.Todos.Remove(todo);
    await db.SaveChangesAsync();
    return Results.Ok();
});

app.Run();