namespace Orders.Domain.Operations;
using static Orders.Domain.Models.Order;
public abstract class OrderOperation
{
    public IOrder Transform(IOrder order) => order switch
    {
        UnvalidatedOrder unvalidated => OnUnvalidated(unvalidated),
        ValidatedOrder validated => OnValidated(validated),
        CalculatedOrder calculated => OnCalculated(calculated),
        InvalidOrder invalid => OnInvalid(invalid),
        PlacedOrder placed => OnPlaced(placed),
        _ => throw new NotImplementedException($"Starea {order.GetType().Name} nu este tratată.")
    };

    protected virtual IOrder OnUnvalidated(UnvalidatedOrder order) => order;
    protected virtual IOrder OnValidated(ValidatedOrder order) => order;
    protected virtual IOrder OnCalculated(CalculatedOrder order) => order;
    protected virtual IOrder OnInvalid(InvalidOrder order) => order;
    protected virtual IOrder OnPlaced(PlacedOrder order) => order;
}