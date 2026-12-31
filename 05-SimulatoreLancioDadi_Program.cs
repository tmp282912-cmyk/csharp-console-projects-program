// Autore: Tommaso Pallotta
// Progetto: Sfida ai Dadi contro la CPU

using System;

namespace SimulatoreLancioDadi
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Sfida ai Dadi - Tommaso Pallotta";

            Random dado = new Random();
            int puntiUtente = 0;
            int puntiCpu = 0;
            int roundTotali = 5;

            Console.WriteLine($"=== SFIDA AI DADI ({roundTotali} ROUND) ===");

            for (int round = 1; round <= roundTotali; round++)
            {
                Console.WriteLine($"\nRound {round} - Premi INVIO per lanciare il dado...");
                Console.ReadLine();

                int lancioUtente = dado.Next(1, 7);
                int lancioCpu = dado.Next(1, 7);

                Console.WriteLine($"Tommaso ha ottenuto: {lancioUtente}");
                Console.WriteLine($"CPU ha ottenuto: {lancioCpu}");

                if (lancioUtente > lancioCpu)
                {
                    Console.WriteLine("-> Punto per Tommaso!");
                    puntiUtente++;
                }
                else if (lancioCpu > lancioUtente)
                {
                    Console.WriteLine("-> Punto per la CPU!");
                    puntiCpu++;
                }
                else
                {
                    Console.WriteLine("-> Pareggio!");
                }
            }

            Console.WriteLine("\n=== RISULTATO FINALE ===");
            Console.WriteLine($"Tommaso: {puntiUtente} | CPU: {puntiCpu}");

            if (puntiUtente > puntiCpu)
                Console.WriteLine("VINCITORE: Tommaso Pallotta!");
            else if (puntiCpu > puntiUtente)
                Console.WriteLine("VINCITORE: CPU!");
            else
                Console.WriteLine("PARTITA FINITA IN PAREGGIO!");

            Console.ReadKey();
        }
    }
}
