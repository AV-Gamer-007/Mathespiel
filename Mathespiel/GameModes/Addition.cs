using System;
using System.Collections.Generic;
using System.Text;

using static System.Collections.Specialized.BitVector32;

namespace Mathespiel.GameModes;

internal class Addition : Gamemode
{
    protected override HashSet<string> SupportedSelections { get; } = ["E","Q","T"];

    protected override void OutputDifficlutySelection()
    {
        Console.WriteLine(@"----------------------------------------------------------------------");
        Console.WriteLine("Schwierigkeitgrad:");
        Console.WriteLine(" Easy         (E)");
        Console.WriteLine(" Hard         (Q)");
        Console.WriteLine(" Extrem       (T)");
        Console.WriteLine("----------------------------------------------------------------------");
    }

    Highscore?  AdditonEasy(Highscore? highscore)
    {
        var highscoreValue = highscore?.Score ?? 0;

        int scoreAddition = 0;
        List<int> correctAnswers = new List<int>();

        Timer.Restart();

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
                    
                    //Test1 

                    

                    Timer.Stop();
                    Console.WriteLine($"Dauer :{Timer.Elapsed.TotalSeconds}sekunden ");

                    //Highscore
                    Highscore? outHighscore = null;

                    if (highscoreValue < scoreAddition)
                    {
                        outHighscore = new Highscore(scoreAddition, Timer.Elapsed);
                        Console.WriteLine("Neuer Highscore");


                    }

                    Console.WriteLine($"Richtige Antworten: {scoreAddition}");
                    Console.WriteLine("----------------------------------------------------------------------");


                    foreach (var s in gameRound)
                    {
                        Console.WriteLine(s);
                    }

                    return outHighscore;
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

    return null;
    }
    Highscore? AdditonHard(Highscore? highscore)
    {
        var highscoreValue = highscore?.Score ?? 0;

        int scoreAddition = 0;
        List<int> correctAnswers = new List<int>();

        Timer.Restart();

        Console.WriteLine("Spilemodus: Addition(Hard");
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

                    Timer.Stop();
                    Console.WriteLine($"Dauer :{Timer.Elapsed.TotalSeconds}sekunden ");

                    //Highscore
                    Highscore? outHighscore = null;

                    if (highscoreValue < scoreAddition)
                    {
                        outHighscore = new Highscore(scoreAddition, Timer.Elapsed);
                        Console.WriteLine("Neuer Highscore");


                    }

                    Console.WriteLine($"Richtige Antworten: {scoreAddition}");
                    Console.WriteLine("----------------------------------------------------------------------");


                    foreach (var s in gameRound)
                    {
                        Console.WriteLine(s);
                    }

                    return outHighscore;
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

        return null;
    }
    Highscore? AdditonExtrem(Highscore? highscore)
    {
        var highscoreValue = highscore?.Score ?? 0;

        int scoreAddition = 0;
        List<int> correctAnswers = new List<int>();

        Timer.Restart();

        Console.WriteLine("Spilemodus: Addition(Extram");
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

                    Timer.Stop();
                    Console.WriteLine($"Dauer :{Timer.Elapsed.TotalSeconds}sekunden ");

                    //Highscore
                    Highscore? outHighscore = null;

                    if (highscoreValue < scoreAddition)
                    {
                        outHighscore = new Highscore(scoreAddition, Timer.Elapsed);
                        Console.WriteLine("Neuer Highscore");


                    }

                    Console.WriteLine($"Richtige Antworten: {scoreAddition}");
                    Console.WriteLine("----------------------------------------------------------------------");


                    foreach (var s in gameRound)
                    {
                        Console.WriteLine(s);
                    }

                    return outHighscore;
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

        return null;
    }

    internal override Highscore? NextGame(Highscore? currentHighScore)
    {
        if (string.Equals(_selection, "E", StringComparison.OrdinalIgnoreCase))
           return AdditonEasy(currentHighScore);
        else if (string.Equals(_selection, "Q", StringComparison.OrdinalIgnoreCase))
        {
           return AdditonHard(currentHighScore);
        }
        else if (string.Equals(_selection, "T", StringComparison.OrdinalIgnoreCase))
        {
            return AdditonExtrem(currentHighScore);
        }
        throw new NotImplementedException($"Selection '{_selection}' is not supported");
    }

  
}
