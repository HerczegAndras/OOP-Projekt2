using OOP_Projekt.Model;

internal class Program
{
    private static Random Veletlen = new();

    private static void Main()
    {
        bool kilepes = false;

        while (!kilepes)
        {
            Console.WriteLine("\nKARAKTERVÁLASZTÁS");
            Console.WriteLine("1 - Harcos");
            Console.WriteLine("2 - Varázsló");
            Console.WriteLine("3 - Valkűr");
            Console.WriteLine("4 - Kilépés");
            Console.Write("Válassz egy karaktert: ");

            if (!int.TryParse(Console.ReadLine(), out int valasztas))
            {
                Console.WriteLine("Érvénytelen választás.");
                continue;
            }

            Karakter? karakter = valasztas switch
            {
                1 => HarcosValaszt(),
                2 => VarazsloValaszt(),
                3 => ValkurValaszt(),
                4 => null,
                _ => null
            };

            if (valasztas == 4)
            {
                kilepes = true;
            }
            else if (karakter is null)
            {
                Console.WriteLine("Érvénytelen választás.");
            }
            else
            {
                Csata(karakter);
            }
        }
    }

    private static Karakter ValkurValaszt()
    {
        return new Valkur("Valkűr", 800, 1, 0);
    }

    private static Karakter VarazsloValaszt()
    {
        return new Varazslo("Varázsló", 700, 1, 0);
    }

    private static Karakter HarcosValaszt()
    {
        return new Harcos("Harcos", 950, 1, 0);
    }

    private static void Csata(Karakter karakter)
    {
        int szornyEletero = Veletlen.Next(300, 701);
        Szorny szorny = new("Küklopsz", 200, 1500, szornyEletero);

        Console.WriteLine($"\nKiválasztott karakter: {karakter.Nev}");
        Console.WriteLine($"Életerő: {karakter.Eletero}");
        Console.WriteLine($"Sebzés: {karakter.Sebzes}");
        Console.WriteLine($"A csata egy {szorny.Tipus} ellen kezdődik ({szorny.Eletero} életerő).");

        while (karakter.Eletero > 0 && szorny.Eletero > 0)
        {
            karakter.Tamadas(szorny);
            Console.WriteLine($"{karakter.Nev} támadott. A szörny életereje: {szorny.Eletero}");

            if (szorny.Eletero <= 0)
            {
                Console.WriteLine($"Győztél! Jutalmad: {szorny.Jutalom}");
                karakter.Tapasztalat += szorny.Jutalom;
                break;
            }

            szorny.Tamadas(karakter);
            Console.WriteLine($"A szörny visszatámadott. {karakter.Nev} életereje: {karakter.Eletero}");
        }

        if (karakter.Eletero <= 0)
        {
            Console.WriteLine("Vesztettél!");
        }

        Console.WriteLine("A következő karakterválasztás új csatát indít új szörny-életerővel.");
    }
}