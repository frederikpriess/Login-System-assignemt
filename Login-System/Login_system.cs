using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Farvet_Skrift;


namespace Login_System
{
    public class LoginSystem
    {
        public void Login()
        {
            Farve farve = new Farve();
            string korrektBrugernavn = "elev";
            int korrektKode = 1234;

            // Udskriver toppen af boksen
            Console.WriteLine("╔═══════════════════════════════════════");
            Console.WriteLine("║ (brugernavn = elev)");
            Console.WriteLine("║ (adgangskode = 1234)");
            // Starter en uendelig løkke, som fortsætter indtil korrekt login
            while (true)
            {
                // Beder brugeren om at indtaste brugernavn
                Console.Write("║ Indtast brugernavn: ");
                string? brugernavnInput = Console.ReadLine();

                // Beder brugeren om at indtaste adgangskode
                Console.Write("║ Indtast adgangskode: ");
                bool gyldigKode = int.TryParse(Console.ReadLine(), out int kodeInput); // Tjekker om input er et gyldigt tal

                // Tjekker om både brugernavn og adgangskode er korrekte
                if (brugernavnInput == korrektBrugernavn && gyldigKode && kodeInput == korrektKode)
                {
                    Console.WriteLine("║ Login succesfuldt!"); // Bekræfter succesfuldt login
                    break; // Bryder ud af løkken
                }
                // Hvis brugernavn er korrekt, men adgangskode er forkert
                else if (brugernavnInput == korrektBrugernavn && (!gyldigKode || kodeInput != korrektKode))
                {
                    Console.WriteLine("║ Forkert kode.");
                }
                // Hvis adgangskode er korrekt, men brugernavn er forkert
                else if (brugernavnInput != korrektBrugernavn && gyldigKode && kodeInput == korrektKode)
                {
                    Console.WriteLine("║ Ukendt brugernavn.");
                }
                // Hvis begge dele er forkerte
                else
                {
                    Console.WriteLine("║ Adgang nægtet.");
                }

                // Tilføjer en tom linje for at udvide boksen nedad
                Console.WriteLine("║");
            }

            // Udskriver afslutning og velkomstbesked
            Console.WriteLine("║═══════════════════════════════════════");
            farve.FarvetSkriv($"║   Velkommen til systemet!");
            Console.WriteLine("╚═══════════════════════════════════════");

            farve.FarvetSkriv("░░░░░░▄████▄\r\n░░░░░▐▌░░░░▐▌\r\n░░▄▀▀█▀░░░░▐▌\r\n░░▄░▐▄░░░░░▐▌▀▀▄\r\n▐▀░▄▄░▀▌░▄▀▀░▀▄░▀\r\n▐░▀██▀░▌▐░▄██▄░▌\r\n░▀▄░▄▄▀░▐░░▀▀░░▌\r\n░░░░█░░░░▀▄▄░▄▀\r\n░░░░█░█░░░░█░▐\r\n░░░░█░█░░░▐▌░█\r\n░░░░█░█░░░▐▌░█\r\n░░░░▐▌▐▌░░░█░█\r\n░░░░▐▌░█▄░▐▌░█\r\n░░░░░█░░▀▀▀░░▐▌\r\n░░░░░▐▌░░░░░░█\r\n░░░░░░█▄░░░░▄█\r\n░░░░░░░▀████▀");


            // Venter på at brugeren trykker en tast, før programmet lukker
            Console.ReadKey();
        }
    }
}
