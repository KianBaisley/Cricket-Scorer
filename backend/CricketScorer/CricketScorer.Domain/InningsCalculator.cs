using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace CricketScorer.Domain;

public static class InningsCalculator // Static class for calculating the state of an innings in a cricket match
{
    public static InningsState Calculate(IEnumerable<Delivery> deliveries, int maxOvers)
    // Calculates the state of an innings based on the deliveries and the maximum number of overs. It uses the deliveries to calculate the total runs, wickets, legal balls, and the current striker and non-striker. The maxOvers parameter is used to determine if the innings has ended due to reaching the maximum number of overs.

    {
        // Initialize variables to keep track of the total runs, wickets, legal balls, and the current striker and non-striker
        int totalRuns = 0;
        int wides = 0;
        int noBalls = 0;
        int wickets = 0;
        int legalBalls = 0;
        int? strikerId = null;
        int? nonStrikerId = null;

        foreach (var delivery in deliveries) // Loop through each delivery in the deliveries collection
        {
            if (strikerId == null && nonStrikerId == null) // If statement to check if StrikerId and nonStrikerId is still null (Always use && in an if statement not &)
            {
                strikerId = delivery.StrikerId; // Set strikerId to the StrikerId of the first delivery
                nonStrikerId = delivery.NonStrikerId; // Set nonStrikerId to the NonStrikerId of the first delivery
            }

            bool isLegalBall = delivery.Extra != ExtraType.Wide && delivery.Extra != ExtraType.NoBall; // Determine if the delivery is a legal ball (not a wide or no-ball)

            int runsActuallyRun = delivery.ExtraRuns + delivery.RunsOffBat; // Calculate the total runs scored off the delivery, including runs off the bat and extra runs (if any)

            totalRuns += runsActuallyRun; // Add the runs scored off the bat to the total runs

            if (delivery.Extra == ExtraType.Wide || delivery.Extra == ExtraType.NoBall) // If the delivery is a wide or no-ball, add 1 run to the total runs for the penalty
            {
                totalRuns++; // Increment total runs by 1 for a wide or no-ball delivery
            }
             
            if (delivery.Extra == ExtraType.Wide)
            {
                wides += 1 + runsActuallyRun;
            }

            if (delivery.Extra == ExtraType.NoBall)
            {
                noBalls += 1;
            }

            if (isLegalBall) // If the delivery is a legal ball, increment the legal balls count
            {
                legalBalls++; // Increment the legal balls count for each delivery processed
            }

            if (runsActuallyRun % 2 != 0) // If the runs actually run is odd, swap the striker and non-striker
            {
                (strikerId, nonStrikerId) = (nonStrikerId, strikerId); // C# Swap Tuple Syntax
            }

            if (legalBalls % 6 == 0 && isLegalBall) // If the number of legal balls is a multiple of 6, swap the striker and non-striker to reflect the end of an over
            {
                (strikerId, nonStrikerId) = (nonStrikerId, strikerId); // C# Swap Tuple Syntax
            }
        }

        return new InningsState(totalRuns, wickets, legalBalls, strikerId, nonStrikerId, wides, noBalls); // Return a new InningsState object with the calculated values
    }
}
