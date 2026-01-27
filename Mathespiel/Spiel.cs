using System;
using System.Collections.Generic;
using System.Text;

using Mathespiel.GameModes;

namespace Mathespiel;

internal class Spiel
{
    private Dictionary<Type, Highscore> Highscores = [];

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
            gameMode?.Start();
            while (true)
            {
                var currentHighscore = Highscores.GetValueOrDefault(gameMode.GetType());
                var gamehighscore = gameMode.NextGame(currentHighscore);
                if (gamehighscore != null)
                {
                    Highscores[gameMode.GetType()] = gamehighscore;
                }
            }
        }

    }

    private Gamemode? SelectGameMode()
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
            return new Addition();

        }


        return null;
    }
}
