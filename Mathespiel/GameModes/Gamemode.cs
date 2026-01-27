using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection.Metadata;
using System.Text;

namespace Mathespiel.GameModes;

internal abstract class Gamemode
{
    protected abstract HashSet<string> SupportedSelections { get; }
    public int CurrentScore { get; }
    protected List<Round> gameRound = [];
    protected Stopwatch Timer = new Stopwatch();
    protected string? _selection;

    
    
    internal void Start()

    {


        OutputDifficlutySelection();
        var selection = Console.ReadLine()?.Trim();

        while (selection is null || !SupportedSelections.Contains(selection, EqualityComparer<string>.Create((x, y) => string.Equals(x, y, StringComparison.OrdinalIgnoreCase))))
        {
            Console.WriteLine($"Eingabe {selection}  ist nich gültig");
            selection = Console.ReadLine()?.Trim();

        }
        _selection = selection;
    }   


    internal abstract Highscore? NextGame(Highscore? currentHighScore);

    
    protected abstract void OutputDifficlutySelection();



}
