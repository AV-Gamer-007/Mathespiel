List<Round> Spielerunden = [];



Console.BackgroundColor = ConsoleColor.DarkBlue;
Console.WriteLine("Bitte gebe deien Namen ein");

var name = Console.ReadLine();
var date = DateTime.UtcNow;

Console.WriteLine("----------------------------------------------------------------------");
Console.WriteLine($"Hallo {name?.ToUpper()} heute ist der {date}.Viel Spaß mit dem Spiel !");

var isRunning = true;
while (isRunning)
{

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
        isRunning = false;
    }
    else
    {
        Console.WriteLine(Spielmodus);
    }

   
}

Console.WriteLine("Gespielterunden:");

foreach (var s in Spielerunden)
{
    Console.WriteLine(s);
}

void Additon()
{
    Console.WriteLine("Spilemodus: Addition");
    Console.WriteLine("Zurück ins Menü (x)");
    Console.WriteLine("----------------------------------------------------------------------");
    while (true)
    {

        int Zahl1 = Random.Shared.Next(1, 100);
        int Zahl2 = Random.Shared.Next(1, 100);

        var frage = $"{Zahl1} + {Zahl2}";
        Console.WriteLine(frage);

        var eingabe = Console.ReadLine();
        if (int.TryParse(eingabe, out int lösung))
        {
            if (lösung == Zahl1 + Zahl2)
            {
                Console.WriteLine("Richtige Antwort");
                var RichtigeRunde = new Round(frage, eingabe, true);
                Spielerunden.Add(RichtigeRunde);

            }

            else
            {
                Console.WriteLine("Falsche Antwort");
                var FalscheRunde2 = new Round(frage, eingabe, false);
                Spielerunden.Add(FalscheRunde2);

                break;
            }


        }else if (eingabe == "x")
        {
            Console.WriteLine("Wähle eine Spielmodus");
            break;
        }


        else
        {
            Console.WriteLine("Falsche Eingabe");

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

        var eingabe = Console.ReadLine();
        if (int.TryParse(eingabe, out int lösung))
        {
            if (lösung == Zahl1 - Zahl2)
            {
                Console.WriteLine("Richtige Antwort");
                var RichtigeRunde = new Round(frage, eingabe, true);
                Spielerunden.Add(RichtigeRunde);

            }
            else
            {
                Console.WriteLine("Falsche Antwort");
                var FalscheRunde2 = new Round(frage, eingabe, false);
                Spielerunden.Add(FalscheRunde2);

                break;
            }


        }
        else
        {
            Console.WriteLine("Falsche Eingabe");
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

        var eingabe = Console.ReadLine();
        if (int.TryParse(eingabe, out int lösung))
        {
            if (lösung == Zahl1 * Zahl2)
            {
                Console.WriteLine("Richtige Antwort");
                var RichtigeRunde = new Round(frage, eingabe, true);
                Spielerunden.Add(RichtigeRunde);

            }
            else
            {
                Console.WriteLine("Falsche Antwort");
                var FalscheRunde2 = new Round(frage, eingabe, false);
                Spielerunden.Add(FalscheRunde2);

                break;
            }


        }
        else
        {
            Console.WriteLine("Falsche Eingabe");
        }



    }

}

void Division()
{
    Console.WriteLine("Spielmodus: Division");
    while (true)
    {
        int divisor = Random.Shared.Next(1, 11);
        int quotient = Random.Shared.Next(1, 11);

        int Zahl5 = divisor * quotient;
        int Zahl6 = divisor;

        var frage = $"{Zahl5} / {Zahl6}";
        Console.WriteLine(frage);

        var eingabe = Console.ReadLine();
        if (int.TryParse(eingabe, out int lösung))
        {
            if (lösung == Zahl5 / Zahl6)
            {
                Console.WriteLine("Richtige Antwort ");
                var RichtigeRunde = new Round(frage, eingabe, true);
                Spielerunden.Add(RichtigeRunde);
            }
            else
            {
                Console.WriteLine("Falsche Antwort");
                var FalscheRunde2 = new Round(frage, eingabe, false);
                Spielerunden.Add(FalscheRunde2);

                break;
            }


        }
        else
        {
            Console.WriteLine("Falsche Eingabe");
        }


    }

}

record Round(string Frage, string Antwort, bool Wahr);
