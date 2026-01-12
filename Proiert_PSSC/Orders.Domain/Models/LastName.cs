using Orders.Data.Exceptions;

namespace Orders.Domain.Models;

public record LastName
{
    public string Value { get; }

    internal LastName(string value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            Value = value;
        }
        else
        {
            throw new InvalidLastNameException("Va rugam sa introduceti numele.");
        }
    }

    public static bool TryParse(string value, out LastName? lastname)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            lastname = new LastName(value);
            return true;
        }
        lastname = null;
        return false;
    }
        
    public override string ToString() => Value;
}