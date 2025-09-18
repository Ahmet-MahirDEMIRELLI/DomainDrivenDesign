using MediatR;

namespace DomainDrivenDesign.ConsoleApp;

internal class Program
{
    static void Main(string[] args)
    {
        // BenchmarkRunner.Run<BenchMarkService>();

        //Order order = new();
        //order.CreateOrder(1, "Domates");
        //order.CreateOrder(2, "Elma");
        //order.CreateOrder(3, "Armut");

        //DomainEventDispatcher.Dispatch(order.DomainEvents);
        Console.ReadLine();
    }
}

public class Order
{
    private readonly IMediator _mediator;
    public Order(IMediator mediator)
    {
        _mediator = mediator;
    }
    public int Id { get; set; }
    public string ProductName { get; set; }
    public List<IDomainEvent> DomainEvents { get; } = new();

    public void CreateOrder(int id, string productName)
    {
        Id = id;
        ProductName = productName;

        // kayıt işlemi
        //DomainEvents.Add(new OrderCreatedEvent(id));
        _mediator.Publish(new OrderCompletedEvent(id));
    }
}

public class StockUpdateHandler : INotificationHandler<OrderCompletedEvent>
{
    public Task Handle(OrderCompletedEvent notification, CancellationToken cancellationToken)
    {
        // İşlemler yapılır
        return Task.CompletedTask;
    }
}

public class SendMailHeldler : INotificationHandler<OrderCompletedEvent>
{
    public Task Handle(OrderCompletedEvent notification, CancellationToken cancellationToken)
    {
        // mail gönder
        return Task.CompletedTask;
    }
}

public class SendSmsHeldler : INotificationHandler<OrderCompletedEvent>
{
    public Task Handle(OrderCompletedEvent notification, CancellationToken cancellationToken)
    {
        // sms gönder
        return Task.CompletedTask;
    }
}

public class OrderCompletedEvent : INotification  // MediatR
{
    public int Id { get; }
    public OrderCompletedEvent(int id)
    {
        Id = id;
    }
}

public static class DomainEventDispatcher
{
    public static void Dispatch(List<IDomainEvent> events)
    {
        foreach (var domainEvent in events)
        {
            if (domainEvent is OrderCreatedEvent orderEvent)
            {
                Console.WriteLine($"Order Event işlemi başladı, Id: {orderEvent.OrderId}");
            }
        }
    }
}

public interface IDomainEvent
{

}

public class OrderCreatedEvent : IDomainEvent
{
    public int OrderId { get; }
    public OrderCreatedEvent(int orderId)
    {
        OrderId = orderId;
    }
}

public abstract class Entity : IEquatable<Entity>
{
    public Guid Id { get; init; }
    public Entity(Guid id)
    {
        Id = id;
    }
    public override bool Equals(object? obj)
    {
        if (obj is null)
        {
            return false;
        }

        if (obj is not Entity entity)
        {
            return false;
        }

        if (obj.GetType() != GetType())
        {
            return false;
        }

        return entity.Id == Id;
    }

    public override int GetHashCode()  // Works for Lists
    {
        return Id.GetHashCode();
    }

    public bool Equals(Entity? other)  // IEquatable ile geliyor
    {
        if (other is null)
        {
            return false;
        }

        if (other is not Entity entity)
        {
            return false;
        }

        if (other.GetType() != GetType())
        {
            return false;
        }

        return entity.Id == Id;
    }
}

public class A : Entity
{
    public A(Guid id) : base(id)
    {
    }
}

