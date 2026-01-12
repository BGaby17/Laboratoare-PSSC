using System.Text.RegularExpressions;
using Orders.Data.Exceptions;

namespace Orders.Domain.Models;

public record ProductCode
{
    // Format: P urmat de 4 cifre (ex: P1234)
    private static readonly Regex Pattern = new("^P[0-9]{4}$");

    public string Value { get; }

    internal ProductCode(string value)
    {
        if (Pattern.IsMatch(value))
        {
            Value = value;
        }
        else
        {
            throw new InvalidProductCodeException($"Cod produs invalid: {value}");
        }
    }

    public static bool TryParse(string value, out ProductCode? productCode)
    {
        if (Pattern.IsMatch(value))
        {
            productCode = new ProductCode(value);
            return true;
        }
        productCode = null;
        return false;
    }

    public override string ToString() => Value;
}

