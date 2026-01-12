namespace Orders.Data.Exceptions;

public class InvalidQuantityException : Exception
{
    public InvalidQuantityException(string message) : base(message) { }
}