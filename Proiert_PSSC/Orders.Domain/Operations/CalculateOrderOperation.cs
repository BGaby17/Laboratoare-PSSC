using Orders.Domain.Models;

namespace Orders.Domain.Operations;
using static Orders.Domain.Models.Order;
public class CalculateOrderOperation : OrderOperation
{
    private readonly Func<ProductCode, decimal> _getProductPrice;

    public CalculateOrderOperation(Func<ProductCode, decimal> getProductPrice)
    {
        _getProductPrice = getProductPrice;
    }

    protected override IOrder OnValidated(ValidatedOrder validated)
    {
        var calculatedLines = validated.Lines.Select(line =>
        {
            var price = _getProductPrice(line.Product);
            return new CalculatedOrderLine(line, price * line.Quantity.Value);
        }).ToList();

        var total = calculatedLines.Sum(x => x.Price);

        return new CalculatedOrder(calculatedLines, total, validated.FirstName, validated.LastName, validated.Address);
    }
}