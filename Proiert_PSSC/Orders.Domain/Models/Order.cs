namespace Orders.Domain.Models;

public static class Order
{
    // Interfața marker
    public interface IOrder { }

    // Stare 1: Nevalidată
    public record UnvalidatedOrder(IReadOnlyCollection<UnvalidatedOrderLine> Lines, string FirstName, string LastName, string ShippingAddress) : IOrder;
    // Stare 2: Invalidă (cu erori)
    public record InvalidOrder(IReadOnlyCollection<UnvalidatedOrderLine> Lines, string Reason) : IOrder;

    // Stare 3: Validată (fără prețuri încă)
    public record ValidatedOrder(IReadOnlyCollection<ValidatedOrderLine> Lines, string FirstName, string LastName, Address Address) : IOrder;

    // Stare 4: Calculată (are total)
    public record CalculatedOrder(IReadOnlyCollection<CalculatedOrderLine> Lines, decimal TotalPrice, string FirstName, string LastName, Address Address) : IOrder;
    // Stare 5: Plasată (Final)
    public record PlacedOrder(CalculatedOrder Order, DateTime PlacedDate, string OrderId) : IOrder;
}