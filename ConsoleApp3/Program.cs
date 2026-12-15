
using System;

namespace KontoNaMonety
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Konto kontonaMonety = new Konto();
            Wplatomat automat = new Wplatomat();

           

            automat.WrzucMonety("7 2 1 5 ", kontonaMonety);
           
            
            automat.WrzucMonety("1 1 1 1 0.5 abc", kontonaMonety);
            automat.WrzucMonete(kontonaMonety, "2");
            Bankomat bankomat = new Bankomat();
            bankomat.ZaladujMonety(2m, 3);
            bankomat.ZaladujMonety(1m, 2);
            bankomat.ZaladujMonety(0.5m, 4);
            bankomat.ZaladujMonety(7m, 1); // zły nominał i bankomat go nie przyjmie

            bankomat.Wyplac(kontonaMonety, 4.5m); // uda się
            bankomat.Wyplac(kontonaMonety, 100m); // za mało na koncie
            bankomat.Wyplac(kontonaMonety, 0.3m); // brak takich monet
                                                  // pokaz: ładowanie więcej monet, niż się mieści
            Bankomat probnyBankomat = new Bankomat();
            probnyBankomat.ZaladujMonety(5m, 12); // dwie monety się nie zmieszczą
            
            Konto drugieKonto = new Konto();
            Console.WriteLine("Numer drugiego konta: " + drugieKonto.NumerKonta);

            Console.WriteLine("\n--- PODSUMOWANIE ---");
            // saldo to 8 zl a suma wplat to 12.5 zl bo wyplata z bankomatu zmniejsza saldo
            // ale nie usuwa wplat z historii. historia pamieta tylko wplaty
            // a saldo to wplaty minus wyplaty czyli 12.5 - 4.5 = 8
            Console.WriteLine("Stan konta: " + kontonaMonety.StanKonta() + " zł");
            Console.WriteLine("Numer konta: " + kontonaMonety.NumerKonta);
            Console.WriteLine("Suma wpłat: " + kontonaMonety.SumaWplat() + " zł");
            Console.WriteLine("Największa wpłata: " + kontonaMonety.NajwiekszaWplata() + " zł");
            Console.WriteLine("Największa wpłata na drugim koncie: " + drugieKonto.NajwiekszaWplata() + " zł");
            kontonaMonety.PokazHistorieWplat();

            automat.PokazMonety();
            bankomat.PokazMonety();
        }
    }
}