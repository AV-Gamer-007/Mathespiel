using System;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Runtime.InteropServices.Swift;

namespace Mathespiel;

public class Program 
{
    private static void Main(string[] args)
    {
        List<Round> gameRound = [];

        Console.BackgroundColor = ConsoleColor.DarkBlue;
        Console.WriteLine("Bitte gebe deien Namen ein");

        var name = Console.ReadLine();
        var date = DateTime.UtcNow;

        Console.WriteLine("----------------------------------------------------------------------");
        Console.WriteLine($"Willkommen {name?.ToUpper()} heute ist der {date}.Viel Spaß mit dem Spiel");

        Stopwatch swAddition = new Stopwatch();
        Stopwatch swSubtraktion = new Stopwatch();
        Stopwatch swMultiplikation = new Stopwatch();
        Stopwatch swDivision = new Stopwatch();


        var isRunning = true;

        Highscore? highscoreAddition = null;


        Highscore? highscoreSubtraktion = null;

        Highscore? highscoreMultiplikation = null;

        Highscore? highscoreDivision = null;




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
                Console.WriteLine(@"----------------------------------------------------------------------");
                Console.WriteLine("Schwierigkeitgrad:");
                Console.WriteLine(" Easy         (E)");
                Console.WriteLine(" Hard         (Q)");
                Console.WriteLine(" Extrem       (T)");
                Console.WriteLine("----------------------------------------------------------------------");
                var difficulti = Console.ReadLine()?.Trim();

                if (string.Equals(difficulti, "E", StringComparison.OrdinalIgnoreCase))
                    AdditonEasy();
                else if (string.Equals(difficulti, "Q", StringComparison.OrdinalIgnoreCase))
                {
                    AdditonHard();
                }
                else if (string.Equals(difficulti, "T", StringComparison.OrdinalIgnoreCase))
                {
                    AdditonExtrem();
                }

            }
            else if (gameModeSelection is "2")
            {
                Console.WriteLine(@"----------------------------------------------------------------------");
                Console.WriteLine("Schwierigkeitgrad:");
                Console.WriteLine(" Easy         (E)");
                Console.WriteLine(" Hard         (Q) ");
                Console.WriteLine("----------------------------------------------------------------------");
                var difficulti = Console.ReadLine()?.Trim();


                if (string.Equals(difficulti, "E", StringComparison.OrdinalIgnoreCase))
                    SubtraktionEasy();

                else if (string.Equals(difficulti, "Q", StringComparison.OrdinalIgnoreCase))
                {
                    SubtraktionHard();
                }
            }
            else if (gameModeSelection is "3")
            {

                Console.WriteLine(@"----------------------------------------------------------------------");
                Console.WriteLine("Schwierigkeitgrad:");
                Console.WriteLine(" Easy         (E)");
                Console.WriteLine(" Hard         (Q) ");
                Console.WriteLine("----------------------------------------------------------------------");
                var difficulti = Console.ReadLine()?.Trim();


                if (string.Equals(difficulti, "E", StringComparison.OrdinalIgnoreCase))
                    MultiplikationEasy();
                else if (string.Equals(difficulti, "Q", StringComparison.OrdinalIgnoreCase))
                {
                    MultiplikationHard();
                }
            }//Multiplikation
            else if (gameModeSelection is "4")
            {
                Console.WriteLine(@"----------------------------------------------------------------------");
                Console.WriteLine("Schwierigkeitgrad:");
                Console.WriteLine(" Easy         (E)");
                Console.WriteLine(" Hard         (Q) ");
                Console.WriteLine("----------------------------------------------------------------------");
                var difficulti = Console.ReadLine()?.Trim();


                if (string.Equals(difficulti, "E", StringComparison.OrdinalIgnoreCase))
                    DivisionEasy();

                else if (string.Equals(difficulti, "Q", StringComparison.OrdinalIgnoreCase))
                {
                    DivisionHard();
                }
            }//Division
            else if (string.Equals(gameModeSelection, "x", StringComparison.OrdinalIgnoreCase))
            {

                Console.WriteLine("Aufwiedersehen");
                isRunning = false;
            }//Beenden
            else if (string.Equals(gameModeSelection, "h", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("----------------------------------------------------------------------");
                Console.WriteLine($"Dein Highscore  Addition:        {highscoreAddition?.Score ?? 0} Richtig  {highscoreAddition?.TimeToSolve.TotalSeconds ?? 0:F2} sekunden ");
                Console.WriteLine($"Dein Highscore  Subtraktion:     {highscoreSubtraktion?.Score ?? 0} Richtig {highscoreSubtraktion?.TimeToSolve.TotalSeconds ?? 0:F2} sekunden ");
                Console.WriteLine($"Dein Highscore  Multiplikation:  {highscoreMultiplikation?.Score ?? 0} Richtig {highscoreMultiplikation?.TimeToSolve.TotalSeconds ?? 0:F2} sekunden ");
                Console.WriteLine($"Dein Highscore  Division:        {highscoreDivision?.Score ?? 0} Richtig {highscoreDivision?.TimeToSolve.TotalSeconds ?? 0:F2} sekunden ");
                Console.WriteLine("----------------------------------------------------------------------");

                Thread.Sleep(1500);

            }//Highscore
            else
            {
                Console.WriteLine("Falsche eingabe");
            } // Falsche eingabe text 

        }

        void AdditonEasy()
        {

            int scoreAddition = 0;
            List<int> correctAnswers = new List<int>();

            swAddition.Restart();

            Console.WriteLine("Spilemodus: Addition(Easy");
            Console.WriteLine("Zurück ins Menü (x)");
            Console.WriteLine("----------------------------------------------------------------------");
            while (true)
            {

                int randomNummber1 = Random.Shared.Next(1, 21);
                int radomNummber2 = Random.Shared.Next(1, 21);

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
                        Console.WriteLine("----------------------------------------------------------------------");
                        var wrongRound = new Round(question, input, false, Modus.Addition);
                        gameRound.Add(wrongRound);

                        swAddition.Stop();
                        Console.WriteLine($"Dauer :{swAddition.Elapsed.TotalSeconds}sekunden ");

                        //Highscore
                        if ((highscoreAddition?.Score ?? 0) < scoreAddition)
                        {
                            highscoreAddition = new Highscore(scoreAddition, swAddition.Elapsed);
                            Console.WriteLine("Neuer Highscore");


                        }

                        Console.WriteLine($"Richtige Antworten: {scoreAddition}");
                        Console.WriteLine("----------------------------------------------------------------------");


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
        void AdditonHard()
        {

            int scoreAddition = 0;
            List<int> correctAnswers = new List<int>();

            swAddition.Start();

            Console.WriteLine("Spilemodus: Addition(Hard)");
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

                        swAddition.Stop();
                        Console.WriteLine($"Dauer :{swAddition.Elapsed.TotalSeconds} sekunden ");

                        if ((highscoreAddition?.Score ?? 0) < scoreAddition)
                        {
                            highscoreAddition = new Highscore(scoreAddition, swAddition.Elapsed);
                            Console.WriteLine("Neuer Highscore");
                        }

                        //Runden Verlauf 

                        Console.WriteLine($"Richtige Antworten: {scoreAddition}");
                        Console.WriteLine("----------------------------------------------------------------------");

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
        void AdditonExtrem()
        {

            int scoreAddition = 0;
            List<int> correctAnswers = new List<int>();

            swAddition.Start();

            Console.WriteLine("Spilemodus: Addition(Extrem)");
            Console.WriteLine("Zurück ins Menü (x)");
            Console.WriteLine("----------------------------------------------------------------------");
            while (true)
            {

                int randomNummber1 = Random.Shared.Next(1, 1001);
                int radomNummber2 = Random.Shared.Next(1, 1001);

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

                        swAddition.Stop();
                        Console.WriteLine($"Dauer :{swAddition.Elapsed.TotalSeconds} sekunden ");

                        if ((highscoreAddition?.Score ?? 0) < scoreAddition)
                        {
                            highscoreAddition = new Highscore(scoreAddition, swAddition.Elapsed);
                            Console.WriteLine("Neuer Highscore");
                        }

                        //Runden Verlauf 

                        Console.WriteLine($"Richtige Antworten: {scoreAddition}");
                        Console.WriteLine("----------------------------------------------------------------------");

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

        void SubtraktionEasy()
        {
            int scoreSubtraktion = 0;
            List<int> correctAnwser = new List<int>();

            swSubtraktion.Start();

            Console.WriteLine("Spielmodus:Subtraktion(Easy)");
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

                        swSubtraktion.Stop();
                        Console.WriteLine($"Dauer :{swSubtraktion.Elapsed.TotalSeconds} sekunden ");

                        if ((highscoreSubtraktion?.Score ?? 0) < scoreSubtraktion)
                        {
                            highscoreSubtraktion = new Highscore(scoreSubtraktion, swSubtraktion.Elapsed);
                            Console.WriteLine("Neuer Highscore");
                        }


                        //Runden Verlauf
                        Console.WriteLine($"Richtige Antworten: {scoreSubtraktion}");
                        Console.WriteLine("----------------------------------------------------------------------");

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
        void SubtraktionHard()
        {
            int scoreSubtraktion = 0;
            List<int> correctAnwser = new List<int>();

            swSubtraktion.Start();

            Console.WriteLine("Spielmodus:Subtraktion(Hard");
            Console.WriteLine("Zurück ins Menü (x)");
            Console.WriteLine("----------------------------------------------------------------------");

            while (true)
            {

                int randomNummber1 = Random.Shared.Next(1, 1000);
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

                        swSubtraktion.Stop();
                        Console.WriteLine($"Dauer :{swSubtraktion.Elapsed.TotalSeconds} sekunden ");

                        if ((highscoreSubtraktion?.Score ?? 0) < scoreSubtraktion)
                        {
                            highscoreSubtraktion = new Highscore(scoreSubtraktion, swSubtraktion.Elapsed);
                            Console.WriteLine("Neuer Highscore");
                        }



                        //Runden Verlauf
                        Console.WriteLine($"Richtige Antworten: {scoreSubtraktion}");
                        Console.WriteLine("----------------------------------------------------------------------");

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

        void MultiplikationEasy()
        {
            int scoreMultiplikation = 0;
            List<int> correctAnswer = new List<int>();

            swMultiplikation.Start();

            Console.WriteLine("Spielmodus:Multiplikation(Easy)");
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

                        swMultiplikation.Stop();
                        Console.WriteLine($"Dauer :{swMultiplikation.Elapsed.TotalSeconds} sekunden ");

                        if ((highscoreMultiplikation?.Score ?? 0) < scoreMultiplikation)
                        {
                            highscoreMultiplikation = new Highscore(scoreMultiplikation, swMultiplikation.Elapsed);
                        }




                        //Runden Verlauf
                        Console.WriteLine($"Richtige Antworten: {scoreMultiplikation}");
                        Console.WriteLine("----------------------------------------------------------------------");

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
        void MultiplikationHard()
        {
            int scoreMultiplikation = 0;
            List<int> correctAnswer = new List<int>();

            Console.WriteLine("Spielmodus:Multiplikation(Hard)");
            Console.WriteLine("Zurück ins Menü (x)");
            Console.WriteLine("----------------------------------------------------------------------");

            while (true)
            {

                int randomNummber1 = Random.Shared.Next(1, 21);
                int randomNummber2 = Random.Shared.Next(1, 21);

                swMultiplikation.Start();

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

                        swMultiplikation.Stop();
                        Console.WriteLine($"Dauer :{swMultiplikation.Elapsed.TotalSeconds} sekunden ");


                        if ((highscoreMultiplikation?.Score ?? 0) < scoreMultiplikation)
                        {
                            highscoreMultiplikation = new Highscore(scoreMultiplikation, swMultiplikation.Elapsed);
                        }





                        //Runden Verlauf
                        Console.WriteLine($"Richtige Antworten: {scoreMultiplikation}");
                        Console.WriteLine("----------------------------------------------------------------------");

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

        void DivisionEasy()
        {
            int scoreDivision = 0;
            List<int> correctAnswer = new List<int>();

            swDivision.Start();

            Console.WriteLine("Spielmodus: Division(Easy)");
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

                        swDivision.Stop();
                        Console.WriteLine($"Dauer :{swDivision.Elapsed.TotalSeconds} sekunden ");


                        if ((highscoreDivision?.Score ?? 0) < scoreDivision)
                        {
                            highscoreDivision = new Highscore(scoreDivision, swDivision.Elapsed);
                        }



                        //Runden Verlauf
                        Console.WriteLine($"Richtige Antworten: {scoreDivision}");
                        Console.WriteLine("----------------------------------------------------------------------");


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
        void DivisionHard()
        {
            int scoreDivision = 0;
            List<int> correctAnswer = new List<int>();

            Console.WriteLine("Spielmodus: Division(Hard)");
            Console.WriteLine("Zurück ins Menü (x)");
            Console.WriteLine("----------------------------------------------------------------------");

            while (true)
            {
                int divisor = Random.Shared.Next(1, 21);
                int quotient = Random.Shared.Next(1, 21);

                swDivision.Start();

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

                        swDivision.Stop();
                        Console.WriteLine($"Dauer :{swDivision.Elapsed.TotalSeconds} sekunden ");

                        if ((highscoreDivision?.Score ?? 0) < scoreDivision)
                        {
                            highscoreDivision = new Highscore(scoreDivision, swDivision.Elapsed);
                        }



                        //Runden Verlauf
                        Console.WriteLine($"Richtige Antworten: {scoreDivision}");
                        Console.WriteLine("----------------------------------------------------------------------");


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
    }
}

record Round(string question, string answer, bool Correct, Modus RoundMode);
public enum Modus
{
    Addition, Subtraktion, Multiplikation, Divison

}