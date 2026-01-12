namespace Orders.Domain.Events;
using static Orders.Domain.Models.Order;
public static class OrderPlacedEvent
{
    public interface IOrderPlacedEvent { }

    public record OrderPlacedSucceededEvent(string OrderId, decimal TotalPrice, DateTime Date) : IOrderPlacedEvent;

    public record OrderPlacedFailedEvent(string Reason) : IOrderPlacedEvent;

    // Extensie pentru a transforma Starea Finală -> Eveniment
    public static IOrderPlacedEvent ToEvent(this IOrder order) =>
        order switch
        {
            PlacedOrder placed => new OrderPlacedSucceededEvent(placed.OrderId, placed.Order.TotalPrice, placed.PlacedDate),
            InvalidOrder invalid => new OrderPlacedFailedEvent(invalid.Reason),
            _ => new OrderPlacedFailedEvent("Stare necunoscută la finalizarea workflow-ului")
        };
}