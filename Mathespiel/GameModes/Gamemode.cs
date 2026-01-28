using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection.Metadata;
using System.Text;

namespace Mathespiel.GameModes;

internal abstract class Gamemode
{
    protected virtual HashSet<string> SupportedSelections { get; } = [];
    public int CurrentScore { get; }
    protected List<Round> gameRound = [];
    protected Stopwatch Timer = new Stopwatch();
    protected string? _selection;

    
    
    internal void Start()

    {


        OutputDifficlutySelection();
        var selection = MakeSelection();

        while (!ValidateSelection(selection))
        {
            Console.WriteLine($"Eingabe {selection}  ist nich gültig");
            selection = MakeSelection();

        }
        _selection = selection;

        
    }   
    private bool ValidateSelection(string? selection)
    {
        if (SupportedSelections.Count is 0 )
        {
            return true;
        }
        if (selection is null)
        {

            return false;
        }
        return SupportedSelections.Contains(selection, EqualityComparer<string>.Create((x, y) => string.Equals(x, y, StringComparison.OrdinalIgnoreCase)));
    }

    internal virtual Highscore? NextGame(Highscore? currentHighScore)
    {
        return null;
    }

    protected virtual void OutputDifficlutySelection()
    {

    }

    internal abstract bool HasNextGame();

    protected virtual string? MakeSelection()
    {
        return Console.ReadLine()?.Trim();
    }


}


