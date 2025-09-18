using DomainDrivenDesign.Domain.Abstractions;
using DomainDrivenDesign.Domain.Shared;

namespace DomainDrivenDesign.Domain.Orders;
public sealed class Order : Entity
{
    private Order(Guid id) : base(id)
    {

    }
    public Order(Guid id, string orderNumber, DateTime createDate, OrderStatusEnum status) : base(id)
    {
        OrderNumber = orderNumber;
        CreateDate = createDate;
        Status = status;
    }

    public string OrderNumber { get; private set; }
    public DateTime CreateDate { get; private set; }
    public OrderStatusEnum Status { get; private set; }
    public ICollection<OrderLine> OrderLines { get; private set; } = new List<OrderLine>();

    public void CreateOrder(List<CreateOrderDto> createOrderDtos)
    {


        foreach (var item in createOrderDtos)
        {
            if (item.Quantity < 1)
            {
                throw new ArgumentException("Sipariş adeti 1'den az olamaz");
            }

            // Kalan iş kuralları

            OrderLine orderLine = new(
                Guid.NewGuid(),
                Id,
                item.ProductId,
                item.Quantity,
                new(item.Amount, Currency.FromCode(item.Currency))
            );

            OrderLines.Add(orderLine);
        }
    }

    public void RemoveOrderLine(Guid orderLineId)
    {
        var orderLine = OrderLines.FirstOrDefault(ol => ol.Id == orderLineId);
        if (orderLine is null)
        {
            throw new ArgumentException("Silmek istediğiniz sipariş kalemi bulunamadı");
        }

        OrderLines.Remove(orderLine);
    }
}
