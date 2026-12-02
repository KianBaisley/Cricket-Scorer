using System;
using System.Collections.Generic;
using System.Text;

namespace CricketScorer.Domain;

public static class InningsCalculator // Static class for calculating the state of an innings in a cricket match
{
    public static InningsState Calculate(IEnumerable<Delivery> deliveries, int maxOvers) 
        // Calculates the state of an innings based on the deliveries and the maximum number of overs. It uses the deliveries to calculate the total runs, wickets, legal balls, and the current striker and non-striker. The maxOvers parameter is used to determine if the innings has ended due to reaching the maximum number of overs.
    {
        throw new NotImplementedException(); 
    }
}
