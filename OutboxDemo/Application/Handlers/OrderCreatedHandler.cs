using OutboxDemo.Application.Events;

namespace OutboxDemo.Application.Handlers;

public static class OrderCreatedHandler
{
    public static Task Handle(OrderCreated evt)
    {
        Console.WriteLine($"✅ Order Created Event Received: {evt.OrderId}");
        return Task.CompletedTask;
    }
}