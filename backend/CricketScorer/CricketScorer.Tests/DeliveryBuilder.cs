using CricketScorer.Domain;

namespace CricketScorer.Tests
{
    public static class DeliveryBuilder
    {
        public static Delivery Dot() => Runs(0); // Method to create a delivery with 0 runs (dot ball)

        public static Delivery Runs(int runs) => new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, RunsOffBat: runs); 
        // Method to create a delivery with a specified number of runs off the bat. It uses default values for StrikerId, NonStrikerId, and BowlerId for simplicity in tests.

        public static Delivery Wide(int extraRuns = 0) => new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, Extra: ExtraType.Wide, ExtraRuns: extraRuns); 
        // Method to create a wide delivery with an optional number of extra runs. It uses default values for StrikerId, NonStrikerId, and BowlerId for simplicity in tests.

        public static Delivery NoBall(int batRuns = 0, int extraRuns = 0) => new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, Extra: ExtraType.NoBall, RunsOffBat: batRuns, ExtraRuns: extraRuns);
        // Method to create a no-ball delivery with optional runs off the bat and extra runs. It uses default values for StrikerId, NonStrikerId, and BowlerId for simplicity in tests.

        public static Delivery Bye(int runs) => new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, Extra: ExtraType.Bye, ExtraRuns: runs); // Method to create a bye delivery with a specified number of runs. It uses default values for StrikerId, NonStrikerId, and BowlerId for simplicity in tests.

        public static Delivery LegBye(int runs) => new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, Extra: ExtraType.LegBye, ExtraRuns: runs); // Method to create a leg-bye delivery with a specified number of runs. It uses default values for StrikerId, NonStrikerId, and BowlerId for simplicity in tests.
    }

}
