namespace Orders.Data.Exceptions;

public class InvalidFirstNameException : Exception
{
    public InvalidFirstNameException(string message) : base(message) { }
}