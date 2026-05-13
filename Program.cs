var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options => {
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors();
var expenses = new List<Expense>();

app.MapGet("/expenses", () =>
{
    return Results.Ok(expenses);
})
.WithName("GetExpenses");

app.MapPost("/expenses", (Expense newExpense) =>
{
    newExpense = newExpense with { Id = expenses.Count + 1, Date = DateTime.Now };
    expenses.Add(newExpense);
    return Results.Created($"/expenses/{newExpense.Id}", newExpense);
})
.WithName("AddExpense");

app.Run();

public record Expense(int Id, string Title, decimal Amount, string Category, DateTime Date);