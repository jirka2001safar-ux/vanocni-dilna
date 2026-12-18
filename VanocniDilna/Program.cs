namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        Console.WriteLine();
        List<string> seznamDarku = new List<string>();
        NacteniDarku(seznamDarku);
        VypisDarku(seznamDarku);
        PocetDarku(seznamDarku);
    }

    static void NacteniDarku(List<string> seznamDarku)
    {
        int count = 1;
        bool prazdnyRadek = false;
        while (!prazdnyRadek)
        {
            Console.Write($"Nactete nazev {count}. darku: ");
            string nazevDarku = Console.ReadLine();
            if (string.IsNullOrEmpty(nazevDarku))
            {
                prazdnyRadek = true;
            }
            else
            {
                seznamDarku.Add(nazevDarku);
                Console.WriteLine("Byl uspesne pridan darek: " + nazevDarku);
            }
            count++;
        }
        Console.WriteLine("Konec pridavani darku!");
    }

    static void VypisDarku(List<string> seznamDarku)
    {
        Console.WriteLine("\nVsechny darky v seznamu: ");
        for (int i = 0; i < seznamDarku.Count; i++)
        {
            Console.WriteLine($"{i + 1}. darek: {seznamDarku[i]}");
        }
    }

    static void PocetDarku(List<string> seznamDarku)
    {
        int pocetDarku = seznamDarku.Count;
        Console.WriteLine($"\nPocet vasich darku: {pocetDarku}");
        Console.Write("Zmacknete libovolnou klavesu pro ukonceni!");
        Console.ReadLine();
    }
}