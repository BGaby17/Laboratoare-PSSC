using Orders.Domain.Models;
using static Orders.Domain.Models.Order;

namespace Orders.Domain.Operations;

public class ValidateOrderOperation : OrderOperation
{
    private readonly Func<string, bool> _checkProductExists;

    public ValidateOrderOperation(Func<string, bool> checkProductExists)
    {
        _checkProductExists = checkProductExists;
    }

    protected override IOrder OnUnvalidated(UnvalidatedOrder unvalidated)
    {
        var validatedLines = new List<ValidatedOrderLine>();
        var errors = new List<string>();

        // Validare Adresă
        if (!Address.TryParse(unvalidated.ShippingAddress, out var address))
        {
            errors.Add($"Adresă invalidă: {unvalidated.ShippingAddress}");
        }
        
        if (!FirstName.TryParse(unvalidated.FirstName, out var firstname))
        {
            errors.Add($"Prenume invalid: {unvalidated.FirstName}");
        }
        
        if (!LastName.TryParse(unvalidated.LastName, out var lastname))
        {
            errors.Add($"Nume invalid: {unvalidated.LastName}");
        }

        // Validare Produse
        foreach (var line in unvalidated.Lines)
        {
            if (ProductCode.TryParse(line.ProductCode, out var code) && Quantity.TryParse(line.Quantity, out var qty))
            {
                if (_checkProductExists(code!.Value))
                {
                    validatedLines.Add(new ValidatedOrderLine(code, qty!));
                }
                else
                {
                    errors.Add($"Produs inexistent: {line.ProductCode}");
                }
            }
            else
            {
                errors.Add($"Date invalide linie: {line.ProductCode}, Cantitate: {line.Quantity}");
            }
        }
        
        if (errors.Any())
        {
            return new InvalidOrder(unvalidated.Lines, string.Join("; ", errors));
        }

        return new ValidatedOrder(validatedLines, unvalidated.FirstName, unvalidated.LastName, address!);
    }
}