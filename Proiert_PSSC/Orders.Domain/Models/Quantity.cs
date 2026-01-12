using Orders.Data.Exceptions;

public record Quantity
{
    public int Value { get; }

    internal Quantity(int value)
    {
        if (value > 0)
        {
            Value = value;
        }
        else
        {
            throw new InvalidQuantityException($"Cantitatea trebuie să fie pozitivă: {value}");
        }
    }

    public static bool TryParse(int value, out Quantity? quantity)
    {
        if (value > 0)
        {
            quantity = new Quantity(value);
            return true;
        }
        quantity = null;
        return false;
    }
}