using Orders.Data.Exceptions;

namespace Orders.Domain.Models;

public record FirstName
{
    public string Value { get; }  
    
    internal FirstName(string value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            Value = value;
        }
        else
        {
            throw new InvalidFirstNameException("Va rugam sa introduceti prenumele.");
        }
    }
    
    public static bool TryParse(string value, out FirstName? firstname)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            firstname = new FirstName(value);
            return true;
        }
        firstname = null;
        return false;
    }
        
    public override string ToString() => Value;
} 