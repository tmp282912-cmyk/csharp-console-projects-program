// Autore: Tommaso Pallotta
// Progetto: Indovina il Numero (1-100)

using System;

namespace IndovinaIlNumero
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Indovina il Numero - Tommaso Pallotta";

            Random generatore = new Random();
            int numeroSegreto = generatore.Next(1, 101);
            int tentativo;
            int contatoreTentativi = 0;

            Console.WriteLine("=== INDOVINA IL NUMERO (1 - 100) ===");

            do
            {
                Console.Write("\nInserisci il tuo tentativo: ");
                tentativo = Convert.ToInt32(Console.ReadLine());
                contatoreTentativi++;

                if (tentativo < numeroSegreto)
                {
                    Console.WriteLine("Troppo basso! Riprova.");
                }
                else if (tentativo > numeroSegreto)
                {
                    Console.WriteLine("Troppo alto! Riprova.");
                }
                else
                {
                    Console.WriteLine($"\nComplimenti! Hai indovinato il numero {numeroSegreto} in {contatoreTentativi} tentativi.");
                }

            } while (tentativo != numeroSegreto);

            Console.ReadKey();
        }
    }
}
