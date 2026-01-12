using Orders.Data.Exceptions;

namespace Orders.Domain.Models;

public record Address
{
    public string Value { get; }

    internal Address(string value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            Value = value;
        }
        else
        {
            throw new InvalidAddressException("Va rugam sa introduceti adresa.");
        }
    }

    public static bool TryParse(string value, out Address? address)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            address = new Address(value);
            return true;
        }
        address = null;
        return false;
    }
        
    public override string ToString() => Value;
}