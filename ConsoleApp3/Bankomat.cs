using System;

namespace KontoNaMonety
{
    internal class Bankomat : Automat
    {
        public override string Nazwa
        {
            get { return "Bankomat"; }
        }
        public Bankomat()
        {
            pojemnosc = 10;
        }

        public void ZaladujMonety(decimal nominal, int ilosc)
        {
            int indeks = Array.IndexOf(Nominaly.Lista, nominal);

            if (indeks == -1)
            {
                Console.WriteLine("Bankomat nie obsługuje nominału " + nominal + " zł. Nic nie załadowano.");

                return;
            }

            if (ilosc <= 0)
            {
                Console.WriteLine("Liczba monet musi być większa od zera.");
                return;
            }

            int zaladowane = ilosc;

            if (ilosc > WolneMiejsce(indeks))
            {
                zaladowane = WolneMiejsce(indeks);
            }

            int niezmiescilo = ilosc - zaladowane;

            iloscMonet[indeks] += zaladowane;
            Console.WriteLine("Załadowano " + zaladowane + " monet po " + nominal + " zł.");

            if (niezmiescilo > 0)
            {
                Console.WriteLine("Nie zmieściło się " + niezmiescilo + " monet po " + nominal + " zł.");
            }

        }
        
                public void Wyplac(Konto konto, decimal kwota)
        {
            if (kwota <= 0)
            {
                Console.WriteLine("Odmowa: kwota musi być większa od zera.");
                return;
            }

            if (kwota > konto.StanKonta())
            {
                Console.WriteLine("Odmowa: brak środków na koncie.");
                return;
            }

            // liczymy na próbę, jeszcze nic nie zabieramy
            int[] doWydania = new int[Nominaly.Lista.Length];
            decimal pozostalo = kwota;

            for (int i = 0; i < Nominaly.Lista.Length; i++)
            {
                while (pozostalo >= Nominaly.Lista[i] && doWydania[i] < iloscMonet[i])
                {
                    doWydania[i]++;
                    pozostalo -= Nominaly.Lista[i];
                }
            }
            if (pozostalo != 0)
            {
                Console.WriteLine("Odmowa: bankomat nie może wydać dokładnie " + kwota + " zł.");
                return;
            }

            konto.Wyplac(kwota);
            Console.WriteLine("Wypłacono " + kwota + " zł. Wydane monety:");

            for (int i = 0; i < Nominaly.Lista.Length; i++)
            {
                if (doWydania[i] > 0)
                {
                    iloscMonet[i] -= doWydania[i];
                    Console.WriteLine(Nominaly.Lista[i] + " zł: " + doWydania[i] + " szt.");
                }
            }
        }





    }
    }
