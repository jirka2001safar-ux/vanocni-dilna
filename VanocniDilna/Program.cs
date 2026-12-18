namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        Console.WriteLine();
        List<string> seznamDarku = new List<string>();
        List<double> seznamCen = new List<double>();
        NacteniDarku(seznamDarku, seznamCen);
        VypisDarku(seznamDarku, seznamCen);
        PocetDarku(seznamDarku, seznamCen);
    }

    static void NacteniDarku(List<string> seznamDarku, List<double> cenyDarku)
    {
        int count = 1;
        bool prazdnyRadek = false;
        bool spravnyVstup = false;
        string nazevDarku;
        double cenaDarku = 0;
        while (!prazdnyRadek)
        {
            do
            {
                Console.Write($"Nactete nazev {count}. darku: ");
                nazevDarku = Console.ReadLine();
                Console.Write($"Vypiste cenu {count}. darku: ");
                try
                {
                    cenaDarku = double.Parse(Console.ReadLine());
                    spravnyVstup = true;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Spatny format ceny!");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Moc velka cena!");
                }
                catch (ArgumentNullException)
                {
                    Console.WriteLine("Musite neco zadat!");
                }
                
            } while (!spravnyVstup);
            if (string.IsNullOrEmpty(nazevDarku))
            {
                prazdnyRadek = true;
            }
            else
            {
                seznamDarku.Add(nazevDarku);
                cenyDarku.Add(cenaDarku);
                Console.WriteLine($"Byl uspesne pridan darek: {nazevDarku}, cena: {cenaDarku}");
            }
            count++;
        }
        Console.WriteLine("Konec pridavani darku!");
    }

    static void VypisDarku(List<string> seznamDarku, List<double> cenyDarku)
    {
        Console.WriteLine("\nVsechny darky v seznamu: ");
        for (int i = 0; i < seznamDarku.Count; i++)
        {
            Console.WriteLine($"{i + 1}. darek: {seznamDarku[i]}, cena: {cenyDarku[i]}");
        }
    }

    static void PocetDarku(List<string> seznamDarku, List<double> cenyDarku)
    {
        int pocetDarku = seznamDarku.Count;
        double celkovaCena = 0;
        for (int i = 0; i < pocetDarku; i++)
        {
            celkovaCena += cenyDarku[i];
        }
        Console.WriteLine($"\nPocet vasich darku: {pocetDarku}");
        Console.WriteLine($"Celkova cena: {celkovaCena}");
        Console.Write("Zmacknete libovolnou klavesu pro ukonceni!");
        Console.ReadLine();
    }
}