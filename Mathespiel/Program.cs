using System.Security;
using System.Security.AccessControl;

namespace Mathespiel
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("Bitte gebe deien Namen ein");

            var name = Console.ReadLine();
            var date = DateTime.UtcNow;
            Console.WriteLine("---------------------------------------------------------------");
            Console.WriteLine($"Halllo {name.ToUpper()} heute ist der {date}.Viel Spaß mit dem Spiel !");

            Console.WriteLine("---------------------------------------------------------------");
            Console.WriteLine("Wähle den Schwierigkeitsgrad:");
            Console.WriteLine("Einfach (1)");
            Console.WriteLine("Mittel  (2)");
            Console.WriteLine("Schwer  (3)");
            Console.WriteLine("---------------------------------------------------------------");




            string? cki = Console.ReadLine();
            bool Auswahl = int.TryParse(cki, out int Spielmodus);
            if (Auswahl)
            {

                if (cki == ("1")) Console.WriteLine("Schwierigkeit: Einfach");

                else if (cki == ("2")) Console.WriteLine("Schwierigkeit: Mittel");

                else if (cki == "3") Console.WriteLine("Schwiergigkeit: Schwer");

            }
            else
            {
                Console.WriteLine("Ungültige Eingabe");

            

                
            }
        }
    }
}
