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
    }
}