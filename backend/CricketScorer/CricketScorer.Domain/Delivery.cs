using System;
using System.Collections.Generic;
using System.Text;

namespace CricketScorer.Domain;

// Extras convention:
// - The 1-run penalty for a wide or no-ball is added by the calculator. Never store it here.
// - ExtraRuns = additional runs run (beyond the penalty for wides/no-balls; all runs for byes/leg-byes).
// - Runs run = RunsOffBat + ExtraRuns

public record Delivery( // Record for a single delivery in a cricket match 
    int StrikerId,
    int NonStrikerId,
    int BowlerId,
    int RunsOffBat = 0,
    ExtraType Extra = ExtraType.None,
    int ExtraRuns = 0,
    WicketType Wicket = WicketType.None,
    int? DismissedPlayerId = null,
    int? FielderId = null);
