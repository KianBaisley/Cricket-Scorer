using System;
using System.Collections.Generic;
using System.Text;

namespace CricketScorer.Domain;

public record InningsState( // Record for the state of an innings in a cricket match
    int TotalRuns, 
    int Wickets,
    int LegalBalls, 
    int? StrikerId,
    int? NonStrikerId) 
{
    public string Overs => $"{LegalBalls / 6}.{LegalBalls % 6}"; // Returns the overs in the format "X.Y" where X is the number of completed overs and Y is the number of balls in the current over
}

