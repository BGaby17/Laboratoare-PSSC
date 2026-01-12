namespace Orders.Data.Exceptions;

public class InvalidLastNameException : Exception
{
    public InvalidLastNameException(string message) : base(message) { }
}