using System;
using System.Collections.Generic;
using System.Text;

namespace Mathespiel.GameModes;

internal class ShowHighscore : Gamemode
{
    public ShowHighscore(Dictionary<Type, Highscore> highscores)
    {
        var additionHighscore = highscores.GetValueOrDefault(typeof(Addition));
        Console.WriteLine("----------------------------------------------------------------------");
        Console.WriteLine($"Dein Highscore  Addition:           {additionHighscore?.Score ?? 0} Richtig  {additionHighscore?.TimeToSolve.TotalSeconds ?? 0:F2} sekunden");

        
        var subtraktionHighscore = highscores.GetValueOrDefault(typeof(Subtraktion));

        Console.WriteLine($"Dein Highscore  Subtraktion:        {subtraktionHighscore?.Score ?? 0} Richtig  {subtraktionHighscore?.TimeToSolve.TotalSeconds ?? 0:F2} sekunden");


        var MultiplikationHighscore = highscores.GetValueOrDefault(typeof(Multiplikation));

        Console.WriteLine($"Dein Highscore  Multiplikation:     {MultiplikationHighscore?.Score ?? 0} Richtig  {MultiplikationHighscore?.TimeToSolve.TotalSeconds ?? 0:F2} sekunden");


        var DivisionHighscore = highscores.GetValueOrDefault(typeof(Division));

        Console.WriteLine($"Dein Highscore  Division:           {DivisionHighscore?.Score ?? 0} Richtig  {DivisionHighscore?.TimeToSolve.TotalSeconds ?? 0:F2} sekunden");

        Thread.Sleep(1750);
    }

    internal override bool HasNextGame()
    {
        return false;
    }

    protected override string? MakeSelection()
    {
        return null;
    }


}
