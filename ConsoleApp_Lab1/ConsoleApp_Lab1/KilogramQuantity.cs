namespace ConsoleApp_Lab1;

public record KilogramQuantity(decimal nr) : IQuantity
{
    public decimal GetValue() => nr;
    public override string ToString() => nr.ToString() + " " + "Kilogram.";
}