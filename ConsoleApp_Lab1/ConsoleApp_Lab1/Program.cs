namespace ConsoleApp_Lab1;

class Program
{
    static void Main(string[] args)
    {
        Cos obiet = new Cos();

        while (true)
        {
            Console.WriteLine("1. Adauga produs");
            Console.WriteLine("2. Sterge produs");
            Console.WriteLine("3. Afisaza produs");
            Console.WriteLine("4. Iesire");
            Console.WriteLine("Alege optiunea: ");
            
            string opt = Console.ReadLine();

            switch (opt)
            {
                case "1":
                    Console.Write("Nume Produs: ");
                    string num = Console.ReadLine();

                    Console.Write("Pret pe bucata/Kg: ");
                    int pret = int.Parse(Console.ReadLine());

                    Console.Write("Tip cantitate u/k: ");
                    string tip = Console.ReadLine();

                    IQuantity catiate;
                    if (tip == "u")
                    {
                        Console.Write("Cate bucati: ");
                        int bucati = int.Parse(Console.ReadLine());
                        catiate = new UnitQuantity(bucati);
                    }
                    else
                    {
                        Console.Write("Cate kilograne: ");
                        int catitate = int.Parse(Console.ReadLine());
                        catiate = new UnitQuantity(catitate);
                    }
                    
                    obiet.AdugareProdus(new Produs(num, pret),catiate); 
                    
                    break;
                case "2":
                    Console.Write("Numele produsului care vrei s-al stergeti: ");
                    string numee = Console.ReadLine();
                    obiet.StergereProdus(numee);
                    break;
                case "3":
                    obiet.AfisareProdus();
                    break;
                case "4":
                    return; 
                    break;
                default:
                    Console.WriteLine("Optiune gresita");
                    break;
            }
        }
        
    }
}