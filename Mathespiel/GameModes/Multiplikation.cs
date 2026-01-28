using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace Mathespiel.GameModes;

internal class Multiplikation : Gamemode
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
    Highscore? MultiplikationEasy(Highscore? highscore)
    {
        var highscoreValue = highscore?.Score ?? 0;

        int scoreMultiplikation = 0;
        List<int> correctAnswers = new List<int>();

        Timer.Restart();
        Console.WriteLine("----------------------------------------------------------------------");
        Console.WriteLine("Spilemodus: Multiplikation(Easy)");
        Console.WriteLine("Spiel verlassen (x)");
        Console.WriteLine("Zurück ins Menü (m)");
        Console.WriteLine("----------------------------------------------------------------------");
        while (true)
        {
            int randomNummber1 = Random.Shared.Next(1, 11);
            int radomNummber2 = Random.Shared.Next(1, 11);

            var question = $"{randomNummber1} * {radomNummber2}";
            Console.WriteLine(question);

            var input = Console.ReadLine();
            if (int.TryParse(input, out int answer))
            {
                if (answer == randomNummber1 * radomNummber2)
                {
                    Console.WriteLine("Richtige Antwort");

                    scoreMultiplikation++;

                    var correctRound = new Round(question, input, true, Modus.Multiplikation);
                    gameRound.Add(correctRound);
                }
                else
                {
                    Console.WriteLine("Falsche Antwort");
                    Console.WriteLine("----------------------------------------------------------------------");
                    var wrongRound = new Round(question, input, false, Modus.Multiplikation);
                    gameRound.Add(wrongRound);

                    Timer.Stop();
                    Console.WriteLine($"Dauer :{Timer.Elapsed.TotalSeconds}sekunden ");

                    Highscore? outHighscore = null;

                    if (highscoreValue < scoreMultiplikation)
                    {
                        outHighscore = new Highscore(scoreMultiplikation, Timer.Elapsed, Modus.Multiplikation);
                        Console.WriteLine("Neuer Highscore");
                    }

                    Console.WriteLine($"Richtige Antworten: {scoreMultiplikation}");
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
    Highscore? MultiplikationHard(Highscore? highscore)
    {
        var highscoreValue = highscore?.Score ?? 0;

        int scoreMultiplikation = 0;
        List<int> correctAnswers = new List<int>();

        Timer.Restart();
        Console.WriteLine("----------------------------------------------------------------------");
        Console.WriteLine("Spilemodus: Multiplikation(Hard)");
        Console.WriteLine("Spiel verlassen (x)");
        Console.WriteLine("Zurück ins Menü (m)");
        Console.WriteLine("----------------------------------------------------------------------");
        while (true)
        {
            int randomNummber1 = Random.Shared.Next(1, 101);
            int radomNummber2 = Random.Shared.Next(1, 101);

            var question = $"{randomNummber1} * {radomNummber2}";
            Console.WriteLine(question);

            var input = Console.ReadLine();
            if (int.TryParse(input, out int answer))
            {
                if (answer == randomNummber1 * radomNummber2)
                {
                    Console.WriteLine("Richtige Antwort");

                    scoreMultiplikation++;

                    var correctRound = new Round(question, input, true, Modus.Multiplikation);
                    gameRound.Add(correctRound);
                }
                else
                {
                    Console.WriteLine("Falsche Antwort");
                    Console.WriteLine("----------------------------------------------------------------------");
                    var wrongRound = new Round(question, input, false, Modus.Multiplikation);
                    gameRound.Add(wrongRound);

                    Timer.Stop();
                    Console.WriteLine($"Dauer :{Timer.Elapsed.TotalSeconds}sekunden ");

                    Highscore? outHighscore = null;

                    if (highscoreValue < scoreMultiplikation)
                    {
                        outHighscore = new Highscore(scoreMultiplikation, Timer.Elapsed, Modus.Multiplikation);
                        Console.WriteLine("Neuer Highscore");
                    }

                    Console.WriteLine($"Richtige Antworten: {scoreMultiplikation}");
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
    

    Highscore? MultiplikationExtrem(Highscore? highscore)
    {
        var highscoreValue = highscore?.Score ?? 0;

        int scoreMultiplikation = 0;
        List<int> correctAnswers = new List<int>();

        Timer.Restart();
        Console.WriteLine("----------------------------------------------------------------------");
        Console.WriteLine("Spilemodus: Multiplikation(Extrem)");
        Console.WriteLine("Spiel verlassen (x)");
        Console.WriteLine("Zurück ins Menü (m)");
        Console.WriteLine("----------------------------------------------------------------------");
        while (true)
        {
            int randomNummber1 = Random.Shared.Next(1, 101);
            int radomNummber2 = Random.Shared.Next(1, 101);

            var question = $"{randomNummber1} * {radomNummber2}";
            Console.WriteLine(question);

            var input = Console.ReadLine();
            if (int.TryParse(input, out int answer))
            {
                if (answer == randomNummber1 * radomNummber2)
                {
                    Console.WriteLine("Richtige Antwort");

                    scoreMultiplikation++;

                    var correctRound = new Round(question, input, true, Modus.Multiplikation);
                    gameRound.Add(correctRound);
                }
                else
                {
                    Console.WriteLine("Falsche Antwort");
                    Console.WriteLine("----------------------------------------------------------------------");
                    var wrongRound = new Round(question, input, false, Modus.Multiplikation);
                    gameRound.Add(wrongRound);

                    Timer.Stop();
                    Console.WriteLine($"Dauer :{Timer.Elapsed.TotalSeconds}sekunden ");

                    Highscore? outHighscore = null;

                    if (highscoreValue < scoreMultiplikation)
                    {
                        outHighscore = new Highscore(scoreMultiplikation, Timer.Elapsed, Modus.Multiplikation);
                        Console.WriteLine("Neuer Highscore");
                    }

                    Console.WriteLine($"Richtige Antworten: {scoreMultiplikation}");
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
            return MultiplikationEasy(currentHighScore);
        else if (string.Equals(_selection, "Q", StringComparison.OrdinalIgnoreCase))
        {
            return MultiplikationHard(currentHighScore);
        }
        else if (string.Equals(_selection, "T", StringComparison.OrdinalIgnoreCase))
        {
            return MultiplikationExtrem(currentHighScore);
        }
        throw new NotImplementedException($"Selection '{_selection}' is not supported");
    }

    internal override bool HasNextGame()
    {
        return !_isFinished;
    }
}


