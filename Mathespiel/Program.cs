List<Round> Spielerunden = [];



Console.BackgroundColor = ConsoleColor.DarkBlue;
Console.WriteLine("Bitte gebe deien Namen ein");

var name = Console.ReadLine();
var date = DateTime.UtcNow;

Console.WriteLine("----------------------------------------------------------------------");
Console.WriteLine($"Halllo {name?.ToUpper()} heute ist der {date}.Viel Spaß mit dem Spiel !");



string Spielmodus = $@"----------------------------------------------------------------------
Schwierigkeitsgrad:
Addition        (1)
Subtrstion      (2)
Multiplikation  (3)
Division        (4)
Exit            (x)
----------------------------------------------------------------------";

Console.WriteLine(Spielmodus);


var Spielmodusauswahl = Console.ReadLine()?.Trim();

if (Spielmodusauswahl is "1")
{
    Additon();
}
else if (Spielmodusauswahl is "2")
{
    Subtraktion();
}
else if (Spielmodusauswahl is "3")
{
    Multiplikation();
}
else if (Spielmodusauswahl is "4")
{
    Division();
}
else if (string.Equals(Spielmodusauswahl, "x", StringComparison.OrdinalIgnoreCase))
{
    Console.WriteLine("Aufwiedersehen");
}
else
{
    Console.WriteLine(Spielmodus);
}
Console.WriteLine("Gespielterunden:");
foreach (var s in Spielerunden)
{
    Console.WriteLine(s);
}

void Additon()
{
    Console.WriteLine("Spilemodus: Addition");
    while (true)
    {

        int Zahl1 = Random.Shared.Next(1, 100);
        int Zahl2 = Random.Shared.Next(1, 100);

        var frage = $"{Zahl1} + {Zahl2}";
        Console.WriteLine(frage);
        var lösung = Console.ReadLine();


        if (int.Parse(lösung) == Zahl1 + Zahl2)
        {
            Console.WriteLine("Richtige Antwort");
            var RichtigeRunde = new Round(frage, lösung, true);
            Spielerunden.Add(RichtigeRunde);


        }
        else
        {
            Console.WriteLine("Falsche Antwort");
            var FalscheRunde = new Round(frage, lösung, false);
            Spielerunden.Add(FalscheRunde);
            break;
        }
    }



}

void Subtraktion()
{
    Console.WriteLine("Spielmodus:Subtraktion");


    while (true)
    {

        int Zahl1 = Random.Shared.Next(1, 100);
        int Zahl2 = Random.Shared.Next(1, Zahl1);

        var frage = $"{Zahl1} - {Zahl2}";
        Console.WriteLine(frage);
        var lösung = Console.ReadLine();


        if (int.Parse(lösung) == Zahl1 - Zahl2)
        {
            Console.WriteLine("Richtige Antwort");
            var RichtigeRunde = new Round(frage, lösung, true);
            Spielerunden.Add(RichtigeRunde);


        }
        else
        {
            Console.WriteLine("Falsche Antwort");
            var FalscheRunde = new Round(frage, lösung, false);
            Spielerunden.Add(FalscheRunde);
            break;
        }
    }
}

void Multiplikation()
{
    Console.WriteLine("Spielmodus:Multiplikation");


    while (true)
    {

        int Zahl1 = Random.Shared.Next(1, 10);
        int Zahl2 = Random.Shared.Next(1, 10);

        var frage = $"{Zahl1} * {Zahl2}";
        Console.WriteLine(frage);
        var lösung = Console.ReadLine();


        if (int.Parse(lösung) == Zahl1 * Zahl2)
        {
            Console.WriteLine("Richtige Antwort");
            var RichtigeRunde = new Round(frage, lösung, true);
            Spielerunden.Add(RichtigeRunde);


        }
        else
        {
            Console.WriteLine("Falsche Antwort");
            var FalscheRunde = new Round(frage, lösung, false);
            Spielerunden.Add(FalscheRunde);










            break;
        }
    }
}

void Division()
{
    Console.WriteLine("Spielmodus: Division");
}










record Round(string Frage, string Antwort, bool Wahr);
