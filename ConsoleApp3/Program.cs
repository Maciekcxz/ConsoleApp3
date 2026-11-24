using System;
using ConsoleApp3;

namespace KontoNaMonety
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Tworzymy konto, automat do wpłat i osobny bankomat.
            Konto konto = new Konto();
            Konto drugieKonto = new Konto();
            Automat automat = new Automat();
            Bankomat bankomat = new Bankomat();

            Console.WriteLine("Numer konta: " + konto.NumerKonta);
            Console.WriteLine("Numer drugiego konta: " + drugieKonto.NumerKonta);

            // Wpłacamy monety przez automat do wpłat.
            // Zaakceptowane monety zwiększą saldo konta.
            // Czwarta moneta 5 zł pokazuje, że automat ma ograniczoną pojemność.
            automat.WrzucMonety("5 5 5 5 2 2 1 1 0.5 0.5 abc 7", konto);

            // Wpłata na drugie konto pokazuje, że konta mają osobne salda.
            automat.WrzucMonety("1 0.5", drugieKonto);

            Console.WriteLine();

            // Serwisant ładuje własne monety do bankomatu.
            // Te monety nie pochodzą z automatu do wpłat.
            bankomat.ZaladujMonety(5m, 2);
            bankomat.ZaladujMonety(2m, 3);
            bankomat.ZaladujMonety(1m, 5);
            bankomat.ZaladujMonety(0.5m, 4);

            Console.WriteLine();

            // Bankomat może wydać 7 zł jako 5 zł + 2 zł.
            bankomat.Wyplac(konto, 7m);

            Console.WriteLine();

            // Ta wypłata jest większa niż saldo konta.
            bankomat.Wyplac(konto, 100m);

            Console.WriteLine();

            // Konto ma pieniądze, ale bankomat nie ma monet 20 i 10 groszy.
            // Dlatego nie może wydać dokładnie 4,30 zł.
            bankomat.Wyplac(konto, 4.30m);

            Console.WriteLine();

            // Pokazujemy końcowe saldo i historię wpłat.
            Console.WriteLine("Końcowy stan konta: " + konto.StanKonta() + " zł");
            konto.PokazHistorieWplat();

            // Pokazujemy również monety, które zostały w automacie do wpłat.
            automat.PokazMonety();

            Console.WriteLine();

            // Pokazujemy końcową zawartość bankomatu.
            bankomat.PokazMonety();
        }
    }
}