namespace ConsoleApp_Lab1;

public record ProdusCos(Produs produs, IQuantity catitate)
{
    public int Pret() => catitate switch
    {
        UnitQuantity u => u.nr * produs.pret,
        KilogramQuantity k =>(int)k.nr * produs.pret,
        _ => 0
    };
}