using System;

namespace KontoNaMonety
{
    internal class Bankomat
    {
        private int[] iloscMonet = new int[Nominaly.Lista.Length];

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

            iloscMonet[indeks] += ilosc;
            Console.WriteLine("Załadowano " + ilosc + " monet po " + nominal + " zł.");

        }
        public void PokazMonety()
        {

            Console.WriteLine("\nMonety w bankomacie:");

            decimal suma = 0;

            for (int i = 0; i < Nominaly.Lista.Length; i++)
            {
                Console.WriteLine(Nominaly.Lista[i] + " zł: " + iloscMonet[i]);

                suma += Nominaly.Lista[i] * iloscMonet[i];
            }

            Console.WriteLine("Łączna wartość: " + suma + " zł");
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
