using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farvet_Skrift
{
    public class Farve
    {
        public void FarvetSkriv(string tekstblok, int delay = 100)
        {
            ConsoleColor[] farver = new ConsoleColor[]
            {
            ConsoleColor.Red,
            ConsoleColor.Yellow,
            ConsoleColor.Green,
            ConsoleColor.Cyan,
            ConsoleColor.Blue,
            ConsoleColor.Magenta
            };

            // Gem startposition
            int startX = Console.CursorLeft;
            int startY = Console.CursorTop;

            // Split ASCII-art i linjer
            string[] linjer = tekstblok.Split('\n');

            // Skriv først ASCII'en uden farver (reserver plads)
            foreach (string linje in linjer)
                Console.WriteLine(linje);

            while (true) // kontinuerlig animation
            {
                if (Console.KeyAvailable)
                {
                    Console.ReadKey(true); // stop animation, hvis man trykker en tast
                    break;
                }

                for (int y = 0; y < linjer.Length; y++)
                {
                    for (int x = 0; x < linjer[y].Length; x++)
                    {
                        Console.SetCursorPosition(startX + x, startY + y);
                        Console.ForegroundColor = farver[(x + y + Environment.TickCount / delay) % farver.Length];
                        Console.Write(linjer[y][x]);
                    }
                }
                Thread.Sleep(delay);
            }

            Console.ResetColor();
            Console.SetCursorPosition(startX, startY + linjer.Length);
            Console.WriteLine();
        }
    }
}
