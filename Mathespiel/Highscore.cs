using System;
using System.Collections.Generic;
using System.Text;

using Mathespiel.GameModes;

namespace Mathespiel;

public record Highscore(int Score,TimeSpan TimeToSolve,Modus Modus);


