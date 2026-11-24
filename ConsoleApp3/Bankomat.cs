using System;
using KontoNaMonety;

namespace ConsoleApp3
{
    internal class Bankomat
    {
        // Bankomat ma własne monety. Nie dostaje monet z automatu do wpłat.
        private int[] liczbaMonet = new int[Automat.Nominaly.Length];

        public void ZaladujMonety(decimal nominal, int ile)
        {
            // Sprawdzamy, czy taki nominał istnieje na wspólnej liście.
            int numer = Array.IndexOf(Automat.Nominaly, nominal);

            if (numer == -1)
            {
                Console.WriteLine("Nie można załadować monety " + nominal + " zł.");
                return;
            }

            if (ile <= 0)
            {
                Console.WriteLine("Liczba monet musi być większa od zera.");
                return;
            }

            // Serwisant wkłada monety do bankomatu.
            liczbaMonet[numer] += ile;
            Console.WriteLine("Załadowano " + ile + " monet po " + nominal + " zł.");
        }

        public void Wyplac(Konto konto, decimal kwota)
        {
            // Najpierw sprawdzamy, czy kwota jest poprawna.
            if (kwota <= 0)
            {
                Console.WriteLine("Wypłata odrzucona: kwota musi być większa od zera.");
                return;
            }

            // Bankomat nie może wypłacić więcej, niż jest na koncie.
            if (kwota > konto.StanKonta())
            {
                Console.WriteLine("Wypłata odrzucona: za mało pieniędzy na koncie.");
                return;
            }

            // Tutaj zapisujemy plan wypłaty.
            // Dzięki temu nie zmieniamy niczego, dopóki nie wiemy, że wypłata się uda.
            int[] doWydania = new int[liczbaMonet.Length];
            decimal pozostalo = kwota;

            // Bierzemy najpierw największe monety.
            for (int i = 0; i < Automat.Nominaly.Length; i++)
            {
                int ilePotrzeba = (int)(pozostalo / Automat.Nominaly[i]);
                doWydania[i] = Math.Min(ilePotrzeba, liczbaMonet[i]);
                pozostalo -= doWydania[i] * Automat.Nominaly[i];
            }

            // Zaokrąglamy, żeby uniknąć różnic po przecinku.
            pozostalo = Math.Round(pozostalo, 2);

            // Jeżeli coś zostało, nie da się wydać dokładnej kwoty.
            if (pozostalo != 0)
            {
                Console.WriteLine("Wypłata odrzucona: bankomat nie ma odpowiednich monet.");
                return;
            }

            // Dopiero teraz zmniejszamy konto i wyjmujemy monety.
            konto.Wyplac(kwota);

            for (int i = 0; i < liczbaMonet.Length; i++)
            {
                liczbaMonet[i] -= doWydania[i];
            }

            // Pokazujemy klientowi, co dostał.
            Console.WriteLine("Wypłacono:");

            for (int i = 0; i < doWydania.Length; i++)
            {
                if (doWydania[i] > 0)
                {
                    Console.WriteLine(doWydania[i] + " monet po " + Automat.Nominaly[i] + " zł");
                }
            }
        }

        public void PokazMonety()
        {
            // Pokazujemy monety, które zostały w bankomacie.
            decimal suma = 0;
            Console.WriteLine("Monety w bankomacie:");

            for (int i = 0; i < liczbaMonet.Length; i++)
            {
                Console.WriteLine(Automat.Nominaly[i] + " zł: " + liczbaMonet[i]);
                suma += Automat.Nominaly[i] * liczbaMonet[i];
            }

            Console.WriteLine("Razem: " + suma + " zł");
        }
    }
}