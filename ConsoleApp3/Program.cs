
using System;

namespace KontoNaMonety
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Konto kontonaMonety = new Konto();
            Automat automat = new Automat();

           

            automat.WrzucMonety("7 2 1 5 ", kontonaMonety);
           
            
            automat.WrzucMonety("1 1 1 1 0.5 abc", kontonaMonety);
            automat.WrzucMonete(kontonaMonety, "2");
            Bankomat bankomat = new Bankomat();
            bankomat.ZaladujMonety(2m, 3);
            bankomat.ZaladujMonety(1m, 2);
            bankomat.ZaladujMonety(0.5m, 4);

            bankomat.Wyplac(kontonaMonety, 4.5m); 
            bankomat.Wyplac(kontonaMonety, 100m); 
            bankomat.Wyplac(kontonaMonety, 0.3m);
            bankomat.ZaladujMonety(2m, 3);
            bankomat.ZaladujMonety(1m, 2);
            bankomat.ZaladujMonety(0.5m, 4);

            bankomat.Wyplac(kontonaMonety, 4.5m); // uda się
            bankomat.Wyplac(kontonaMonety, 100m); // za mało na koncie
            bankomat.Wyplac(kontonaMonety, 0.3m); // brak takich monet

            Konto drugieKonto = new Konto();
            Console.WriteLine("Numer drugiego konta: " + drugieKonto.NumerKonta);

            Console.WriteLine("\n--- PODSUMOWANIE ---");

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