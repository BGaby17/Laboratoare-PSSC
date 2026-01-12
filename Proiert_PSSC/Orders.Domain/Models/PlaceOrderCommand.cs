namespace Orders.Domain.Models;

public record PlaceOrderCommand(IReadOnlyCollection<UnvalidatedOrderLine> OrderLines, string FirstName, string LastName, string Address );