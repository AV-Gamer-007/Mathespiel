List<Round> gameRound = [];



Console.BackgroundColor = ConsoleColor.DarkBlue;
Console.WriteLine("Bitte gebe deien Namen ein");

var name = Console.ReadLine();
var date = DateTime.UtcNow;

Console.WriteLine("----------------------------------------------------------------------");
Console.WriteLine($"Willkommen {name?.ToUpper()} heute ist der {date}.Viel Spaß mit dem Spiel");

var isRunning = true;

var highscorAddition= 0;
var highscorSubtraktion = 0;
var highscoreMultiplikation = 0;
var highscoreDivision   = 0;    

while (isRunning)
{

    const string spielmodus = $@"----------------------------------------------------------------------
Schwierigkeitsgrad:
Addition        (1)
Subtrstion      (2)
Multiplikation  (3)
Division        (4)
Highscore       (H)
Exit            (X)
----------------------------------------------------------------------";

    Console.WriteLine(spielmodus);
    var gameModeSelection = Console.ReadLine()?.Trim();


    if (gameModeSelection is "1")
    {
        Additon();
    }//Addition
    else if (gameModeSelection is "2")
    {
        Subtraktion();
    }//Subtraktion
    else if (gameModeSelection is "3")
    {
        Multiplikation();
    }//Multiplikation
    else if (gameModeSelection is "4")
    {
        Division();
    }//Division
    else if (string.Equals(gameModeSelection, "x", StringComparison.OrdinalIgnoreCase))
    {

        Console.WriteLine("Aufwiedersehen");
        isRunning = false;
    }//Beenden
    else if (string.Equals(gameModeSelection, "h", StringComparison.OrdinalIgnoreCase))
    {

        Console.WriteLine($"Dein Highscore in Addition ist : { highscorAddition} ");
        Console.WriteLine($"Dein Highscore in Subtraktion ist : {highscorSubtraktion} ");
        Console.WriteLine($"Dein Highscore in Multiplikation ist : {highscoreMultiplikation} ");
        Console.WriteLine($"Dein Highscore in Division ist : {highscoreDivision} ");
    }//Highscore
    else
    {
        Console.WriteLine("Falsche eingabe");
    } // Falsche eingabe text 

}

void Additon()
{

    int scoreAddition = 0;
    List<int> correctAnswers = new List<int>();


    Console.WriteLine("Spilemodus: Addition");
    Console.WriteLine("Zurück ins Menü (x)");
    Console.WriteLine("----------------------------------------------------------------------");
    while (true)
    {

        int randomNummber1 = Random.Shared.Next(1, 101);
        int radomNummber2 = Random.Shared.Next(1, 101);

        var question = $"{randomNummber1} + {radomNummber2}";
        Console.WriteLine(question);

        var input = Console.ReadLine();
        if (int.TryParse(input, out int answer))
        {
            if (answer == randomNummber1 + radomNummber2)
            {
                Console.WriteLine("Richtige Antwort");
                scoreAddition++;
               
                    

             
                var correctRound = new Round(question, input, true, Modus.Addition);
                gameRound.Add(correctRound);

            }

            else
            {
                Console.WriteLine("Falsche Antwort");
                var wrongRound = new Round(question, input, false, Modus.Addition);
                gameRound.Add(wrongRound);

                if (highscorAddition < scoreAddition)
                {
                    highscorAddition = scoreAddition;
                }

                //Runden Verlauf 

                Console.WriteLine($"Richtige Antworten: {scoreAddition}");

                foreach (var s in gameRound)
                {
                    Console.WriteLine(s);
                }
               


                break;
            }


        }
        else if (input == "x")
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
    int scoreSubtraktion = 0;
    List<int> correctAnwser = new List<int>();

    Console.WriteLine("Spielmodus:Subtraktion");
    Console.WriteLine("Zurück ins Menü (x)");
    Console.WriteLine("----------------------------------------------------------------------");

    while (true)
    {

        int randomNummber1 = Random.Shared.Next(1, 100);
        int randomNummber2 = Random.Shared.Next(1, randomNummber1);

        var question = $"{randomNummber1} - {randomNummber2}";
        Console.WriteLine(question);

        var input = Console.ReadLine();
        if (int.TryParse(input, out int answer))
        {
            if (answer == randomNummber1 - randomNummber2)
            {
                Console.WriteLine("Richtige Antwort");
                scoreSubtraktion++;
                var correctRound = new Round(question, input, true, Modus.Subtraktion);
                gameRound.Add(correctRound);

            }
            else
            {
                Console.WriteLine("Falsche Antwort");
                var wrongAnswer = new Round(question, input, false, Modus.Subtraktion);
                gameRound.Add(wrongAnswer);

                if (highscorSubtraktion < scoreSubtraktion)
                {
                    highscorSubtraktion = scoreSubtraktion;
                }


                //Runden Verlauf
                Console.WriteLine($"Richtige Antworten: {scoreSubtraktion}");

                foreach (var s in gameRound)
                {
                    Console.WriteLine(s);
                }



                break;
            }


        }
        else if (input == "x")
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

void Multiplikation()
{
    int scoreMultiplikation = 0;
    List<int> correctAnswer = new List<int>();

    Console.WriteLine("Spielmodus:Multiplikation");
    Console.WriteLine("Zurück ins Menü (x)");
    Console.WriteLine("----------------------------------------------------------------------");

    while (true)
    {

        int randomNummber1 = Random.Shared.Next(1, 11);
        int randomNummber2 = Random.Shared.Next(1, 11);

        var question = $"{randomNummber1} * {randomNummber2}";
        Console.WriteLine(question);

        var input = Console.ReadLine();
        if (int.TryParse(input, out int answer))
        {
            if (answer == randomNummber1 * randomNummber2)
            {
                Console.WriteLine("Richtige Antwort");
                scoreMultiplikation++;
                var correctRound = new Round(question, input, true, Modus.Multiplikation);
                gameRound.Add(correctRound);

            }
            else
            {
                Console.WriteLine("Falsche Antwort");
                var wrongRound = new Round(question, input, false, Modus.Multiplikation);
                gameRound.Add(wrongRound);


                if (highscoreMultiplikation < scoreMultiplikation)
                {
                    highscoreMultiplikation = scoreMultiplikation;
                }




                //Runden Verlauf
                Console.WriteLine($"Richtige Antworten: {scoreMultiplikation}");

                foreach (var s in gameRound)
                {
                    Console.WriteLine(s);
                }

                break;
            }


        }
        else if (input == "x")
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

void Division()
{
    int scoreDivision = 0;
    List<int> correctAnswer = new List<int>();

    Console.WriteLine("Spielmodus: Division");
    Console.WriteLine("Zurück ins Menü (x)");
    Console.WriteLine("----------------------------------------------------------------------");

    while (true)
    {
        int divisor = Random.Shared.Next(1, 11);
        int quotient = Random.Shared.Next(1, 11);

        int randomNummber1 = divisor * quotient;
        int randomNummber2 = divisor;

        var question = $"{randomNummber1} / {randomNummber2}";
        Console.WriteLine(question);

        var input = Console.ReadLine();
        if (int.TryParse(input, out int answer))
        {
            if (answer == randomNummber1 / randomNummber2)
            {
                Console.WriteLine("Richtige Antwort ");
                scoreDivision++;
                var corectRound = new Round(question, input, true, Modus.Divison);
                gameRound.Add(corectRound);
            }
            else
            {
                Console.WriteLine("Falsche Antwort");
                var wrongRound = new Round(question, input, false, Modus.Divison);
                gameRound.Add(wrongRound);

                if (highscoreDivision < scoreDivision)
                {
                    highscoreDivision = scoreDivision;
                }


                //Runden Verlauf
                Console.WriteLine($"Richtige Antworten: {scoreDivision}");

                foreach (var s in gameRound)
                {
                    Console.WriteLine(s);
                }

                break;
            }


        }
        //Zurück zum Menü
        else if (input == "x")
        {
            Console.WriteLine("Wähle eine Spielmodus");
            break;
        }
        // Falsche Eingaebe
        else
        {
            Console.WriteLine("Falsche Eingabe");
        }


    }

}

record Round(string question, string answer, bool Correct, Modus RoundMode);
public enum Modus
{
    Addition, Subtraktion, Multiplikation, Divison

}
