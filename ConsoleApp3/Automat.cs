using System;
using System.Globalization;

namespace KontoNaMonety
{
    internal class Automat
    {
        // Ta lista jest używana przez automat i bankomat.
        // Dzięki temu nominały są wpisane w kodzie tylko raz.
        public static readonly decimal[] Nominaly =
        {
            5m, 2m, 1m, 0.5m, 0.2m, 0.1m
        };

        // Automat do wpłat przechowuje maksymalnie trzy monety każdego nominału.
        private int[] liczbaMonet = new int[Nominaly.Length];

        public void WrzucMonety(string tekst, Konto konto)
        {
            // Monety są wpisane jako tekst, np. "5 2 0.5".
            string[] monety = tekst.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int przyjete = 0;
            int zwrocone = 0;

            // Sprawdzamy każdą wpisaną monetę.
            foreach (string tekstMonety in monety)
            {
                // Zamieniamy tekst na liczbę.
                bool jestLiczba = decimal.TryParse(
                    tekstMonety,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out decimal moneta
                );

                if (!jestLiczba)
                {
                    Console.WriteLine("Nieprawidłowa moneta: " + tekstMonety);
                    zwrocone++;
                    continue;
                }

                // Szukamy monety na wspólnej liście nominałów.
                int numer = Array.IndexOf(Nominaly, moneta);

                if (numer == -1)
                {
                    Console.WriteLine("Nieobsługiwany nominał: " + moneta + " zł");
                    zwrocone++;
                    continue;
                }

                // Sprawdzamy, czy w automacie jest miejsce.
                if (liczbaMonet[numer] >= 3)
                {
                    Console.WriteLine("Brak miejsca na monetę: " + moneta + " zł");
                    zwrocone++;
                    continue;
                }

                // Przyjmujemy monetę i wpłacamy ją na konto.
                liczbaMonet[numer]++;
                konto.Wplac(moneta);
                Console.WriteLine("Moneta przyjęta: " + moneta + " zł");
                przyjete++;
            }

            Console.WriteLine("Przyjęto monet: " + przyjete);
            Console.WriteLine("Zwrócono monet: " + zwrocone);
        }

        public void PokazMonety()
        {
            // Pokazujemy monety, które zostały w automacie do wpłat.
            decimal suma = 0;
            Console.WriteLine("Monety w automacie do wpłat:");

            for (int i = 0; i < Nominaly.Length; i++)
            {
                Console.WriteLine(Nominaly[i] + " zł: " + liczbaMonet[i]);
                suma += Nominaly[i] * liczbaMonet[i];
            }

            Console.WriteLine("Razem: " + suma + " zł");
        }
    }
}