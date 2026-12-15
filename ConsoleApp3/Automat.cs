using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace KontoNaMonety
{
    internal abstract class Automat
    {
        protected int[] iloscMonet = new int[Nominaly.Lista.Length];

        protected int pojemnosc = 3;

        public abstract string Nazwa { get; }

        // jedyne miejscew którym liczymy wolne miejsce
        protected int WolneMiejsce(int indeks)
        {
            return pojemnosc - iloscMonet[indeks];
        }

        protected bool CzyJestMiejsce(int indeks)
        {
            return WolneMiejsce(indeks) > 0;
        }

        public void PokazMonety()
        {
            Console.WriteLine("\nMonety w urządzeniu: " + Nazwa);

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