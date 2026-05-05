using OutboxDemo.Infrastructure.Persistence;
using Wolverine;
using Wolverine.Sqlite;
using Wolverine.RabbitMQ;
using OutboxDemo.Application.Events;
using OutboxDemo.Application.Commands;
using Microsoft.Data.Sqlite;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<SqliteConnection>(sp =>
{
    var connString = sp.GetRequiredService<IConfiguration>()
                       .GetConnectionString("Sqlite");

    return new SqliteConnection(connString);
});

builder.Services.AddWolverine(opts =>
{
    opts.PersistMessagesWithSqlite(builder.Configuration.GetConnectionString("Sqlite"));   
    opts.Policies.UseDurableLocalQueues();
    opts.UseRabbitMq("amqp://rabbitmq").AutoProvision();
    opts.PublishMessage<OrderCreated>().ToRabbitQueue("outboxdemo");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
var connectionString = builder.Configuration.GetConnectionString("Sqlite");
DbInitializer.Initialize(connectionString!);

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapPost("/orders", async (CreateOrder cmd, IMessageBus bus) =>
{
    await bus.InvokeAsync(cmd);
    return Results.Ok("Order Created");
});

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
