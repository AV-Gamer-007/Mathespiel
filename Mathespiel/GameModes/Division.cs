using System;
using System.Collections.Generic;
using System.Text;

namespace Mathespiel.GameModes;

internal class Division : Gamemode
{
    private bool _isFinished;

    protected override HashSet<string> SupportedSelections { get; } = ["E", "Q", "T".ToUpper().Trim()];

    protected override void OutputDifficlutySelection()
    {
        Console.WriteLine(@"----------------------------------------------------------------------");
        Console.WriteLine("Schwierigkeitgrad:");
        Console.WriteLine(" Easy         (E)");
        Console.WriteLine(" Hard         (Q)");
        Console.WriteLine(" Extrem       (T)");
        Console.WriteLine("----------------------------------------------------------------------");
    }
    
    Highscore? DivisionEasy(Highscore? highscore)
    {
        var highscoreValue = highscore?.Score ?? 0;

        int scoreDivision = 0;
        List<int> correctAnswers = new List<int>();

        Timer.Restart();
        Console.WriteLine("----------------------------------------------------------------------");
        Console.WriteLine("Spilemodus: Division(Easy)");
        Console.WriteLine("Spiel verlassen (x)");
        Console.WriteLine("Zurück ins Menü (m)");
        Console.WriteLine("----------------------------------------------------------------------");
        while (true)
        {
            int divisor = Random.Shared.Next(1, 21);
            int quotient = Random.Shared.Next(1, 21);

            int randomNummber1 = divisor * quotient;
            int randomNummber2 = divisor;

            var question = $"{randomNummber1} / {randomNummber2}";
            Console.WriteLine(question);

            var input = Console.ReadLine();
            if (int.TryParse(input, out int answer))
            {
                if (answer == randomNummber1 / randomNummber2)
                {
                    Console.WriteLine("Richtige Antwort");

                    scoreDivision++;

                    var correctRound = new Round(question, input, true, Modus.Division);
                    gameRound.Add(correctRound);

                }
                else
                {
                    Console.WriteLine("Falsche Antwort");
                    Console.WriteLine("----------------------------------------------------------------------");
                    var wrongRound = new Round(question, input, false, Modus.Division);
                    gameRound.Add(wrongRound);

                    Timer.Stop();
                    Console.WriteLine($"Dauer :{Timer.Elapsed.TotalSeconds}sekunden ");

                    Highscore? outHighscore = null;

                    if (highscoreValue < scoreDivision)
                    {
                        outHighscore = new Highscore(scoreDivision, Timer.Elapsed, Modus.Division);
                        Console.WriteLine("Neuer Highscore");
                    }

                    Console.WriteLine($"Richtige Antworten: {scoreDivision}");
                    Console.WriteLine("----------------------------------------------------------------------");

                    foreach (var s in gameRound)
                    {
                        Console.WriteLine(s);
                    }

                    _isFinished = true;
                    return outHighscore;
                }
            } 
            else if (string.Equals(input, "x", StringComparison.OrdinalIgnoreCase))
            {
                Spiel.Shutdown();

            } 
            else if (string.Equals(input, "m", StringComparison.OrdinalIgnoreCase))
            {
                _isFinished = true;
                return null;
            }
            else
            {
                Console.WriteLine("Falsche Eingabe");
                continue;
            }
        }
    }
    Highscore? DivisionHard(Highscore? highscore)
    {
        var highscoreValue = highscore?.Score ?? 0;

        int scoreDivision = 0;
        List<int> correctAnswers = new List<int>();

        Timer.Restart();
        Console.WriteLine("----------------------------------------------------------------------");
        Console.WriteLine("Spilemodus: Division(Hard)");
        Console.WriteLine("Spiel verlassen (x)");
        Console.WriteLine("Zurück ins Menü (m)");
        Console.WriteLine("----------------------------------------------------------------------");
        while (true)
        {
            int divisor = Random.Shared.Next(1, 21);
            int quotient = Random.Shared.Next(1, 21);

            int randomNummber1 = divisor * quotient;
            int randomNummber2 = divisor;

            var question = $"{randomNummber1} / {randomNummber2}";
            Console.WriteLine(question);

            var input = Console.ReadLine();
            if (int.TryParse(input, out int answer))
            {
                if (answer == randomNummber1 / randomNummber2)
                {
                    Console.WriteLine("Richtige Antwort");

                    scoreDivision++;

                    var correctRound = new Round(question, input, true, Modus.Division);
                    gameRound.Add(correctRound);
                }
                else
                {
                    Console.WriteLine("Falsche Antwort");
                    Console.WriteLine("----------------------------------------------------------------------");
                    var wrongRound = new Round(question, input, false, Modus.Division);
                    gameRound.Add(wrongRound);

                    Timer.Stop();
                    Console.WriteLine($"Dauer :{Timer.Elapsed.TotalSeconds}sekunden ");

                    Highscore? outHighscore = null;

                    if (highscoreValue < scoreDivision)
                    {
                        outHighscore = new Highscore(scoreDivision, Timer.Elapsed, Modus.Division);
                        Console.WriteLine("Neuer Highscore");
                    }

                    Console.WriteLine($"Richtige Antworten: {scoreDivision}");
                    Console.WriteLine("----------------------------------------------------------------------");

                    foreach (var s in gameRound)
                    {
                        Console.WriteLine(s);
                    }

                    _isFinished = true;
                    return outHighscore;
                }
            } 
            else if (string.Equals(input, "x", StringComparison.OrdinalIgnoreCase))
            {
                Spiel.Shutdown();

            } 
            else if (string.Equals(input, "m", StringComparison.OrdinalIgnoreCase))
            {
                _isFinished = true;
                return null;
            }
            else
            {
                Console.WriteLine("Falsche Eingabe");
                continue;
            }
        }
    }

    Highscore? DivisionExtrem(Highscore? highscore)
    {
        var highscoreValue = highscore?.Score ?? 0;

        int scoreDivision = 0;
        List<int> correctAnswers = new List<int>();

        Timer.Restart();
        Console.WriteLine("----------------------------------------------------------------------");
        Console.WriteLine("Spilemodus: Division(Extrem)");
        Console.WriteLine("Spiel verlassen (x)");
        Console.WriteLine("Zurück ins Menü (m)");
        Console.WriteLine("----------------------------------------------------------------------");
        while (true)
        {
            int divisor = Random.Shared.Next(1, 101);
            int quotient = Random.Shared.Next(1, 101);

            int randomNummber1 = divisor * quotient;
            int randomNummber2 = divisor;

            var question = $"{randomNummber1} / {randomNummber2}";
            Console.WriteLine(question);

            var input = Console.ReadLine();
            if (int.TryParse(input, out int answer))
            {
                if (answer == randomNummber1 / randomNummber2)
                {
                    Console.WriteLine("Richtige Antwort");

                    scoreDivision++;

                    var correctRound = new Round(question, input, true, Modus.Division);
                    gameRound.Add(correctRound);

                }
                else
                {
                    Console.WriteLine("Falsche Antwort");
                    Console.WriteLine("----------------------------------------------------------------------");
                    var wrongRound = new Round(question, input, false, Modus.Division);
                    gameRound.Add(wrongRound);

                    Timer.Stop();
                    Console.WriteLine($"Dauer :{Timer.Elapsed.TotalSeconds}sekunden ");

                    Highscore? outHighscore = null;

                    if (highscoreValue < scoreDivision)
                    {
                        outHighscore = new Highscore(scoreDivision, Timer.Elapsed, Modus.Division);
                        Console.WriteLine("Neuer Highscore");
                    }

                    Console.WriteLine($"Richtige Antworten: {scoreDivision}");
                    Console.WriteLine("----------------------------------------------------------------------");

                    foreach (var s in gameRound)
                    {
                        Console.WriteLine(s);
                    }

                    _isFinished = true;
                    return outHighscore;
                }
            } 
            else if (string.Equals(input, "x", StringComparison.OrdinalIgnoreCase))
            {
                Spiel.Shutdown();

            } 
            else if (string.Equals(input, "m", StringComparison.OrdinalIgnoreCase))
            {
                _isFinished = true;
                return null;
            }
            else
            {
                Console.WriteLine("Falsche Eingabe");
                continue;
            }
        }
    }

    internal override Highscore? NextGame(Highscore? currentHighScore)
    {
        if (string.Equals(_selection, "E", StringComparison.OrdinalIgnoreCase))
            return DivisionEasy(currentHighScore);
        else if (string.Equals(_selection, "Q", StringComparison.OrdinalIgnoreCase))
        {
            return DivisionHard(currentHighScore);
        }
        else if (string.Equals(_selection, "T", StringComparison.OrdinalIgnoreCase))
        {
            return DivisionExtrem(currentHighScore);
        }
        throw new NotImplementedException($"Selection '{_selection}' is not supported");
    }
    internal override bool HasNextGame()
    {
        return !_isFinished;
    }
}


