
using System;
using System.Globalization;

namespace KontoNaMonety
{
    internal class Automat
    {
        private readonly decimal[] PrzyjmowaneMonety = Nominaly.Lista;

        private int[] iloscMonet = new int[Nominaly.Lista.Length];

        private int pojemnosc = 3;

        public void WrzucMonety(string tekstMonet, Konto konto)
        {
            string[] monety = tekstMonet.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            int przyjete = 0;
            int zwrocone = 0;

            foreach (string moneta in monety)
            {
                string zapis = moneta.Replace(",", ".");
                bool czyPoprawna = decimal.TryParse(
                    zapis,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out decimal wartosc
                );

                if (!czyPoprawna)
                {
                    Console.WriteLine("Nieudany odczyt monety: " + moneta);
                    zwrocone++;
                    continue;
                }

                int indeks = Array.IndexOf(PrzyjmowaneMonety, wartosc);

                if (indeks == -1)
                {
                    Console.WriteLine("Zła moneta: " + wartosc);
                    zwrocone++;
                    continue;
                }

                if (iloscMonet[indeks] >= pojemnosc)
                {
                    Console.WriteLine("Brak miejsca na monetę " + wartosc + " zł, zwracam.");
                    zwrocone++;
                    continue;
                }

                iloscMonet[indeks]++;
                konto.Wplac(wartosc);
                Console.WriteLine("Moneta przyjęta: " + wartosc + " zł");

                przyjete++;
            }

            Console.WriteLine("\nPrzyjęte monety: " + przyjete);
            Console.WriteLine("Zwrócone monety: " + zwrocone);
        }

        public void PokazMonety()
        {
            Console.WriteLine("\nMonety w automacie:");

            decimal suma = 0;

            for (int i = 0; i < PrzyjmowaneMonety.Length; i++)
            {
                Console.WriteLine(
                    PrzyjmowaneMonety[i] + " zł: " + iloscMonet[i]
                );

                suma += PrzyjmowaneMonety[i] * iloscMonet[i];
            }

            Console.WriteLine("Łączna wartość: " + suma + " zł");
        }
    }

    internal class Nominaly
    {
        public static readonly decimal[] Lista = { 5m, 2m, 1m, 0.5m, 0.2m, 0.1m };
    }
}