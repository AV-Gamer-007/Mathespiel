using System;
using System.Collections.Generic;
using System.Text;

using Mathespiel.GameModes;

namespace Mathespiel;

internal class Spiel
{
    private readonly Dictionary<Type, Highscore> Highscores = [];

    private string? _name;
    private DateTime _date;

    public void Start()
    {
        Console.BackgroundColor = ConsoleColor.DarkBlue;
        Console.WriteLine("Bitte gebe deien Namen ein");

        _name = Console.ReadLine();
        _date = DateTime.UtcNow;

        Console.WriteLine("----------------------------------------------------------------------");
        Console.WriteLine($"Willkommen {_name?.ToUpper()} heute ist der {_date}.Viel Spaß mit dem Spiel");
        while (true)
        {
            var gameMode = SelectGameMode();
            if (gameMode == null)
            {
                break;
            }
            gameMode.Start();

            while (true)
            {
                if (!gameMode.HasNextGame())
                {
                    break;
                }

                var currentHighscore = Highscores.GetValueOrDefault(gameMode.GetType());
                var gamehighscore = gameMode.NextGame(currentHighscore);
                if (gamehighscore != null)
                {
                    Highscores[gameMode.GetType()] = gamehighscore;
                }
            }
        }

    }

    public Gamemode? SelectGameMode()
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
        while (true)
        {
            Console.WriteLine(spielmodus);
            var gameModeSelection = Console.ReadLine()?.Trim().ToLower();

            if (gameModeSelection is "1")
            {
                return new Addition();

            }
            else if (gameModeSelection is "2")
            {
                return new Subtraktion();
            }
            else if (gameModeSelection is "3")
            {
                return new Multiplikation();
            }else if (gameModeSelection is "4")
            {
                return new Division();
            }
            else if (gameModeSelection is "h")
            {
                return new ShowHighscore(Highscores);
            }
            else if (gameModeSelection is "x")
            {
                Shutdown();
            }

        }


    }
    public static void Shutdown()
    {
        Console.WriteLine("Aufwiedersehen");
        Environment.Exit(0);
    }
}
