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
    }
}