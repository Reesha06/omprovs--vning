using System;

class Program
{
    static void Main()
    {
        Random random = new Random();

        // Namn på saker i butiken
        string[] saker = { "Limpa", "Svärd", "Sköld", "Äpple", "Hjälm" };

        // Vikter på sakerna
        int[] vikter = new int[saker.Length];

        // Slumpar vikter mellan 1 och 100
        for (int i = 0; i < vikter.Length; i++)
        {
            vikter[i] = random.Next(1, 101);
        }

        // Skriver ut alla saker och vikter
        Console.WriteLine("Saker i butiken:");
        for (int i = 0; i < saker.Length; i++)
        {
            Console.WriteLine(saker[i] + " väger " + vikter[i]);
        }

        int maxVikt = 0;

        // Frågar hur mycket man kan bära
        while (maxVikt <= 0)
        {
            Console.Write("\nHur tungt kan din karaktär bära? ");

            if (!int.TryParse(Console.ReadLine(), out maxVikt))
            {
                Console.WriteLine("Skriv ett giltigt tal.");
                maxVikt = 0;
            }
        }

        
    }

    // Metod som kollar vilka saker som inte är för tunga
    static void VisaSakerManKanBära(string[] saker, int[] vikter, int maxVikt)
    {
        Console.WriteLine("\nDu kan bära:");

        for (int i = 0; i < saker.Length; i++)
        {
            if (vikter[i] <= maxVikt)
            {
                Console.WriteLine("- " + saker[i]);
            }
        }
        Console.WriteLine("\nTryck på valfri knapp för att avsluta...");
Console.ReadKey();
   
    }


   

}
