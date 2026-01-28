using System;
using MyLibrary;
class Program
{
    static void Main()
    {
        Console.WriteLine("=== CALCOLATRICE ===");

        try
        {
            Console.Write("Inserisci il primo numero: ");
            double n1 = double.Parse(Console.ReadLine());
            Console.Write("Inserisci il secondo numero: ");
            double n2 = double.Parse(Console.ReadLine());
            Console.Write("Inserisci il terzo numero: ");
            double n3 = double.Parse(Console.ReadLine());

            //Esempio: (n1 + n2) / n3
            double risultato = Calcolatrice.Start(n1).Somma(n2).Dividi(n3).Risultato();

            Console.WriteLine($"Risultato di ({n1} + {n2}) / {n3} = {risultato}");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Errore: divisione per zero!");
        }
        catch(Exception e)
        {
            Console.WriteLine($"Errore imprevisto: {e.Message}");
        }

        Console.WriteLine("Premi un tasto per uscire...");
        Console.ReadKey();
    }
}