using System;
using System.Collections.Generic;

namespace KontoNaMonety
{
    internal class Konto
    {
        // Pieniądze znajdujące się na koncie.
        private decimal saldo;

        // Lista wszystkich poprawnych wpłat.
        private List<decimal> historiaWplat = new List<decimal>();

        // Licznik nadaje każdemu kontu inny numer.
        private static int licznikKont = 0;

        public int NumerKonta { get; }

        public Konto()
        {
            // Przy tworzeniu konta nadajemy mu kolejny numer.
            licznikKont++;
            NumerKonta = licznikKont;
        }

        public void Wplac(decimal kwota)
        {
            // Nie można wpłacić zera ani liczby ujemnej.
            if (kwota <= 0)
            {
                Console.WriteLine("Kwota musi być większa od zera.");
                return;
            }

            // Dodajemy pieniądze do salda i zapisujemy wpłatę.
            saldo += kwota;
            historiaWplat.Add(kwota);
            Console.WriteLine("Wpłacono " + kwota + " zł. Saldo: " + saldo + " zł.");
        }

        public bool Wyplac(decimal kwota)
        {
            // Wypłata jest możliwa tylko dla dodatniej kwoty nie większej niż saldo.
            if (kwota <= 0 || kwota > saldo)
            {
                Console.WriteLine("Nie można wypłacić tej kwoty.");
                return false;
            }

            // Zmniejszamy saldo.
            saldo -= kwota;
            return true;
        }

        public decimal StanKonta()
        {
            // Zwracamy aktualne saldo.
            return saldo;
        }

        public void PokazHistorieWplat()
        {
            // Pokazujemy wszystkie wpłaty.
            Console.WriteLine("Historia wpłat:");
            Console.WriteLine("Liczba wpłat: " + historiaWplat.Count);

            foreach (decimal kwota in historiaWplat)
            {
                Console.WriteLine("Wpłata: " + kwota + " zł");
            }
        }
    }
}