using OutboxDemo.Application.Commands;
using OutboxDemo.Application.Events;
using Wolverine;
using Wolverine.Sqlite;
using Microsoft.Data.Sqlite;

public static class CreateOrderHandler
{
    public static async Task Handle(
        CreateOrder command,
        SqliteConnection connection,
        IMessageBus bus)
    {
        await connection.OpenAsync();
        Console.WriteLine($"DB Path: {connection.DataSource}");

        using var tx = connection.BeginTransaction();

        var orderId = Guid.NewGuid();

        var cmd = connection.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = "INSERT INTO Orders (Id, Product) VALUES ($id, $product)";
        cmd.Parameters.AddWithValue("$id", orderId.ToString());
        cmd.Parameters.AddWithValue("$product", command.Product);

        await cmd.ExecuteNonQueryAsync();

        // 👇 Wolverine will enlist this in same transaction
        await bus.PublishAsync(new OrderCreated(orderId, command.Product));

        await tx.CommitAsync();
    }
}