using System;

class StartPage
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("1 - Logi kirjutamine");
            Console.WriteLine("2 - Riigi otsing");
            Console.WriteLine("3 - Loe ja arvuta");
            Console.WriteLine("4 - Halda autosid");
            Console.Write("Vali: ");
            int valik = int.Parse(Console.ReadLine());

            if (valik == 1)
            {
                Console.Write("Sisesta teade: ");
                string teade = Console.ReadLine();
                AndmeFunktsioonid.KirjutaLogi(teade);
            }
            else if (valik == 2)
            {
                AndmeFunktsioonid.RiigiOtsing();
            }
            else if (valik == 3)
            {
                var tulemus = AndmeFunktsioonid.LoeJaArvuta();
                Console.WriteLine("Summa: " + tulemus.Item1);
                Console.WriteLine("Keskmine: " + tulemus.Item2);
            }
            else if (valik == 4)
            {
                AndmeFunktsioonid.HaldaAutosid();
            }
        }
        catch (Exception e)
        {
            Console.WriteLine("Viga: " + e.Message);
        }
    }
}