
using System;
using System.Globalization;

namespace KontoNaMonety
{
    internal class Wplatomat : Automat
    {
        public override string Nazwa
        {
            get { return "Wpłatomat"; }
        }
        private readonly decimal[] PrzyjmowaneMonety = Nominaly.Lista;

       

        // zwraca wartość przyjętej monety albo 0, gdy ją oddaje
        private decimal PrzyjmijMonete(string moneta)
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
                return 0;
            }

            int indeks = Array.IndexOf(PrzyjmowaneMonety, wartosc);

            if (indeks == -1)
            {
                Console.WriteLine("Zła moneta: " + wartosc);
                return 0;
            }

            if (iloscMonet[indeks] >= pojemnosc)
            {
                Console.WriteLine("Brak miejsca na monetę " + wartosc + " zł, zwracam.");
                return 0;
            }

            iloscMonet[indeks]++;
            Console.WriteLine("Moneta przyjęta: " + wartosc + " zł");
            return wartosc;
        }

        public void WrzucMonete(Konto konto, string moneta)
        {
            konto.Wplac(PrzyjmijMonete(moneta));
        }

        public void WrzucMonety(string tekstMonet, Konto konto)
        {
            string[] monety = tekstMonet.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            int przyjete = 0;
            int zwrocone = 0;
            decimal suma = 0;

            foreach (string moneta in monety)
            {
                decimal wartosc = PrzyjmijMonete(moneta);

                if (wartosc > 0)
                {
                    przyjete++;
                    suma += wartosc;
                }
                else
                {
                    zwrocone++;
                }
            }

            konto.Wplac(suma); // cała garść to jedna wpłata, 0 konto pomija

            Console.WriteLine("\nPrzyjęte monety: " + przyjete);
            Console.WriteLine("Zwrócone monety: " + zwrocone);
        }


        
    }

    internal class Nominaly
    {
        public static readonly decimal[] Lista = { 5m, 2m, 1m, 0.5m, 0.2m, 0.1m };
    }
}