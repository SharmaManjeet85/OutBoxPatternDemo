namespace OutboxDemo.Application.Events;

public record OrderCreated(Guid OrderId, string Product);