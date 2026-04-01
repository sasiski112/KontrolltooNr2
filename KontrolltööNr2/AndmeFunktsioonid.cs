using System;
using System.IO;
using System.Collections.Generic;

class AndmeFunktsioonid
{
    public static void KirjutaLogi(string teade)
    {
        try
        {
            using (StreamWriter sw = new StreamWriter("logi.txt", true))
            {
                sw.WriteLine("[" + DateTime.Now + "] - " + teade);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine("Viga logimisel: " + e.Message);
        }
    }

    public static void RiigiOtsing()
    {
        Dictionary<string, string> riigid = new Dictionary<string, string>()
        {
            {"EE", "Eesti"},
            {"FI", "Soome"},
            {"DE", "Saksamaa"}
        };

        Console.Write("Sisesta riigi kood: ");
        string kood = Console.ReadLine().ToUpper();

        if (riigid.ContainsKey(kood))
        {
            Console.WriteLine("Riik: " + riigid[kood]);
        }
        else
        {
            Console.Write("Pole olemas. Mis riik see on? ");
            string nimi = Console.ReadLine();
            riigid.Add(kood, nimi);
        }

        foreach (KeyValuePair<string, string> r in riigid)
        {
            Console.WriteLine(r.Key + " - " + r.Value);
        }
    }

    public static Tuple<int, double> LoeJaArvuta()
    {
        int summa = 0;
        double keskmine = 0;

        try
        {
            using (StreamReader sr = new StreamReader("arvud.txt"))
            {
                string tekst = sr.ReadToEnd();
                string[] osad = tekst.Split(',');

                foreach (string s in osad)
                {
                    int arv = int.Parse(s);
                    summa += arv;
                }

                keskmine = (double)summa / osad.Length;
            }
        }
        catch (Exception e)
        {
            Console.WriteLine("Viga lugemisel: " + e.Message);
        }

        return new Tuple<int, double>(summa, keskmine);
    }

    public static void HaldaAutosid()
    {
        List<Auto> autod = new List<Auto>()
        {
            new Auto("Toyota", 5.5, 40),
            new Auto("BMW", 8.0, 15),
            new Auto("Audi", 7.0, 5)
        };

        Auto parim = null;
        double max = 0;

        foreach (Auto a in autod)
        {
            double ulatus = a.ArvutaSoiduulatus();
            if (ulatus > max)
            {
                max = ulatus;
                parim = a;
            }
        }

        if (parim != null)
        {
            Console.WriteLine("Suurim ulatus: " + parim.Mudel + " " + max);
        }

        Console.WriteLine("Vähe kütust:");
        foreach (Auto a in autod)
        {
            if (a.PaagisOnKutust < 10)
            {
                Console.WriteLine(a.Mudel);
            }
        }

        SalvestaAutod(autod);
    }

    public static void SalvestaAutod(List<Auto> autod)
    {
        try
        {
            using (StreamWriter sw = new StreamWriter("autod.txt"))
            {
                foreach (Auto a in autod)
                {
                    sw.WriteLine(a.Mudel + "," + a.KutuseKulu + "," + a.PaagisOnKutust);
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine("Viga salvestamisel: " + e.Message);
        }
    }
}

class Auto
{
    public string Mudel { get; set; }
    public double KutuseKulu { get; set; }
    public double PaagisOnKutust { get; set; }

    public Auto(string mudel, double kulu, double paak)
    {
        Mudel = mudel;
        KutuseKulu = kulu;
        PaagisOnKutust = paak;
    }

    public double ArvutaSoiduulatus()
    {
        return (PaagisOnKutust / KutuseKulu) * 100;
    }
}