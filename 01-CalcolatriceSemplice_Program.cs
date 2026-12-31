// Autore: Tommaso Pallotta
// Progetto: Calcolatrice Console in C#

using System;

namespace CalcolatriceSemplice
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Calcolatrice Console - Tommaso Pallotta";

            Console.Write("Inserisci il primo numero: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Inserisci l'operatore (+, -, *, /): ");
            char operatore = Convert.ToChar(Console.ReadLine());

            Console.Write("Inserisci il secondo numero: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            double risultato = 0;
            bool operazioneValida = true;

            switch (operatore)
            {
                case '+':
                    risultato = num1 + num2;
                    break;
                case '-':
                    risultato = num1 - num2;
                    break;
                case '*':
                    risultato = num1 * num2;
                    break;
                case '/':
                    if (num2 != 0)
                    {
                        risultato = num1 / num2;
                    }
                    else
                    {
                        Console.WriteLine("Errore: Impossibile dividere per zero!");
                        operazioneValida = false;
                    }
                    break;
                default:
                    Console.WriteLine("Operatore non riconosciuto.");
                    operazioneValida = false;
                    break;
            }

            if (operazioneValida)
            {
                Console.WriteLine($"\nRisultato: {num1} {operatore} {num2} = {risultato}");
            }

            Console.ReadKey();
        }
    }
}
