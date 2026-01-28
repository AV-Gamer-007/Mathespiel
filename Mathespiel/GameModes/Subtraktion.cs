using System;
using System.Collections.Generic;
using System.Text;

namespace Mathespiel.GameModes;

internal class Subtraktion : Gamemode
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

    Highscore? SubtraktionEasy(Highscore? highscore)
    {
        var highscoreValue = highscore?.Score ?? 0;

        int scoreSubtraktion = 0;
        List<int> correctAnswers = new List<int>();

        Timer.Restart();
        Console.WriteLine("----------------------------------------------------------------------");
        Console.WriteLine("Spilemodus: Subtraktion(Easy)");
        Console.WriteLine("Spiel verlassen (x)");
        Console.WriteLine("Zurück ins Menü (m)");
        Console.WriteLine("----------------------------------------------------------------------");
        while (true)
        {
            int randomNummber1 = Random.Shared.Next(1, 21);
            int radomNummber2 = Random.Shared.Next(1, randomNummber1);

            var question = $"{randomNummber1} - {radomNummber2}";
            Console.WriteLine(question);

            var input = Console.ReadLine();
            if (int.TryParse(input, out int answer))
            {
                if (answer == randomNummber1 - radomNummber2)
                {
                    Console.WriteLine("Richtige Antwort");

                    scoreSubtraktion++;

                    var correctRound = new Round(question, input, true, Modus.Subtraktion);
                    gameRound.Add(correctRound);
                }
                else
                {
                    Console.WriteLine("Falsche Antwort");
                    Console.WriteLine("----------------------------------------------------------------------");
                    var wrongRound = new Round(question, input, false, Modus.Subtraktion);
                    gameRound.Add(wrongRound);

                    Timer.Stop();
                    Console.WriteLine($"Dauer :{Timer.Elapsed.TotalSeconds}sekunden ");

                    Highscore? outHighscore = null;

                    if (highscoreValue < scoreSubtraktion)
                    {
                        outHighscore = new Highscore(scoreSubtraktion, Timer.Elapsed, Modus.Subtraktion);
                        Console.WriteLine("Neuer Highscore");
                    }

                    Console.WriteLine($"Richtige Antworten: {scoreSubtraktion}");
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
    Highscore? SubtraktionHard(Highscore? highscore)
    {
        var highscoreValue = highscore?.Score ?? 0;

        int scoreSubtraktion = 0;
        List<int> correctAnswers = new List<int>();

        Timer.Restart();
        Console.WriteLine("----------------------------------------------------------------------");
        Console.WriteLine("Spilemodus: Subtraktion(Hard)");
        Console.WriteLine("Spiel verlassen (x)");
        Console.WriteLine("Zurück ins Menü (m)");
        Console.WriteLine("----------------------------------------------------------------------");
        while (true)
        {
            int randomNummber1 = Random.Shared.Next(1, 101);
            int radomNummber2 = Random.Shared.Next(1, randomNummber1);

            var question = $"{randomNummber1} - {radomNummber2}";
            Console.WriteLine(question);

            var input = Console.ReadLine();
            if (int.TryParse(input, out int answer))
            {
                if (answer == randomNummber1 - radomNummber2)
                {
                    Console.WriteLine("Richtige Antwort");

                    scoreSubtraktion++;

                    var correctRound = new Round(question, input, true, Modus.Subtraktion);
                    gameRound.Add(correctRound);
                }
                else
                {
                    Console.WriteLine("Falsche Antwort");
                    Console.WriteLine("----------------------------------------------------------------------");
                    var wrongRound = new Round(question, input, false, Modus.Subtraktion);
                    gameRound.Add(wrongRound);

                    Timer.Stop();
                    Console.WriteLine($"Dauer :{Timer.Elapsed.TotalSeconds}sekunden ");

                    Highscore? outHighscore = null;

                    if (highscoreValue < scoreSubtraktion)
                    {
                        outHighscore = new Highscore(scoreSubtraktion, Timer.Elapsed, Modus.Subtraktion);
                        Console.WriteLine("Neuer Highscore");
                    }

                    Console.WriteLine($"Richtige Antworten: {scoreSubtraktion}");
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

    Highscore? SubtraktionExtrem(Highscore? highscore)
    {
        var highscoreValue = highscore?.Score ?? 0;

        int scoreSubtraktion = 0;
        List<int> correctAnswers = new List<int>();

        Timer.Restart();
        Console.WriteLine("----------------------------------------------------------------------");
        Console.WriteLine("Spilemodus: Subtraktion(Extrem)");
        Console.WriteLine("Spiel verlassen (x)");
        Console.WriteLine("Zurück ins Menü (m)");
        Console.WriteLine("----------------------------------------------------------------------");
        while (true)
        {
            int randomNummber1 = Random.Shared.Next(1, 10001);
            int radomNummber2 = Random.Shared.Next(1, randomNummber1);

            var question = $"{randomNummber1} - {radomNummber2}";
            Console.WriteLine(question);

            var input = Console.ReadLine();
            if (int.TryParse(input, out int answer))
            {
                if (answer == randomNummber1 - radomNummber2)
                {
                    Console.WriteLine("Richtige Antwort");

                    scoreSubtraktion++;

                    var correctRound = new Round(question, input, true, Modus.Subtraktion);
                    gameRound.Add(correctRound);
                }
                else
                {
                    Console.WriteLine("Falsche Antwort");
                    Console.WriteLine("----------------------------------------------------------------------");
                    var wrongRound = new Round(question, input, false, Modus.Subtraktion);
                    gameRound.Add(wrongRound);

                    Timer.Stop();
                    Console.WriteLine($"Dauer :{Timer.Elapsed.TotalSeconds}sekunden ");

                    Highscore? outHighscore = null;

                    if (highscoreValue < scoreSubtraktion)
                    {
                        outHighscore = new Highscore(scoreSubtraktion, Timer.Elapsed, Modus.Subtraktion);
                        Console.WriteLine("Neuer Highscore");
                    }

                    Console.WriteLine($"Richtige Antworten: {scoreSubtraktion}");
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
            return SubtraktionEasy(currentHighScore);
        else if (string.Equals(_selection, "Q", StringComparison.OrdinalIgnoreCase))
        {
            return SubtraktionHard(currentHighScore);
        }
        else if (string.Equals(_selection, "T", StringComparison.OrdinalIgnoreCase))
        {
            return SubtraktionExtrem(currentHighScore);
        }
        throw new NotImplementedException($"Selection '{_selection}' is not supported");
    }

    internal override bool HasNextGame()
    {
        return !_isFinished;
    }
}


