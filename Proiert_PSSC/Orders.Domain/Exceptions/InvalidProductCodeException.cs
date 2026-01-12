namespace Orders.Data.Exceptions;

public class InvalidProductCodeException : Exception
{
    public InvalidProductCodeException(string message) : base(message) { }
}