namespace ConsoleApp_Lab1;

public record KilogramQuantity(int nr) : IQuantity
{
    public int GetValue() => nr;
    public override string ToString() => nr.ToString() + " " + "Kilogram.";
}