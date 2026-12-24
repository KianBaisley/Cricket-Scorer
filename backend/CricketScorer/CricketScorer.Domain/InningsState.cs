using System;
using System.Collections.Generic;
using System.Text;

namespace CricketScorer.Domain;

public record InningsState( // Record for the state of an innings in a cricket match (It is used to represent the current state of an innings, including total runs, wickets, legal balls, and the current striker and non-striker.)
    int TotalRuns, 
    int Wickets,
    int LegalBalls, 
    int? StrikerId,
    int? NonStrikerId,
    int Wides,
    int NoBalls) 
{
    public string Overs => $"{LegalBalls / 6}.{LegalBalls % 6}"; // Returns the overs in the format "X.Y" where X is the number of completed overs and Y is the number of balls in the current over
}

