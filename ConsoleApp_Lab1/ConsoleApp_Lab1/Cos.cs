namespace ConsoleApp_Lab1;

public class Cos
{
    private List<ProdusCos> obiect = new();

    public void AdugareProdus(Produs produs, IQuantity caticate)
    {
        obiect.Add(new ProdusCos(produs, caticate));
    }
    
    
    public void StergereProdus(string numeProdus)
    {
       obiect.RemoveAll(i => i.produs.Nume.Equals(numeProdus));
    }

    public void AfisareProdus()
    {
        if (obiect.Count == 0)
        {
            Console.WriteLine("Este gol");
            return;
        }

        foreach (var c in obiect)
        {
            Console.WriteLine(c.produs.Nume +" " + c.produs.pret + " " + c.Pret());
        }
        Console.WriteLine($"Cosul costa : {PretTotal()} lei");
    }

    public int PretTotal()
    {
        int pret = 0;
        foreach (var c in obiect)
        {
            pret += c.Pret();
        }
        return pret;
    }
}