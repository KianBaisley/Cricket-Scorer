using CricketScorer.Domain; // Import the CricketScorer.Domain namespace to access the Delivery record

namespace CricketScorer.Tests
{
    public class RunsAndOversTests
    {
        [Fact] // Attribute to indicate that this is a test method
        public void LegalBalls_ShouldBeCountedCorrectly()
        {
            var deliveries = new[] // Use an array to hold the deliveries for clarity 
            {
                new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, RunsOffBat: 0), // Creates a delivery with 0 runs off the bat 
            };

             var state = InningsCalculator.Calculate(deliveries, maxOvers: 20); // Call the Calculate method to process the deliveries. (var state is for storing the result of the calculation)

            Assert.Equal(1, state.LegalBalls); // Assert that the legal balls count is 1 
        }

        [Theory] // Attribute to indicate that this is a parameterized test method
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        [InlineData(5)]
        [InlineData(6)]
        public void RunsOffTheBat_AreAddedToTheTotal(int runs)
        {
            var deliveries = new[] // Use an array to hold the deliveries for clarity 
            {
                new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, RunsOffBat: runs), // Creates a delivery with runs off the bat based on the parameterized input
            };

             var state = InningsCalculator.Calculate(deliveries, maxOvers: 20); // Call the Calculate method to process the deliveries. (var state is for storing the result of the calculation) 

            Assert.Equal(runs, state.TotalRuns); // Assert that the total runs is equal to the runs scored off the bat
        }

        [Theory]
        [InlineData(0, "0.0")] 
        [InlineData(1, "0.1")]
        [InlineData(6, "1.0")]
        [InlineData(10, "1.4")]
        [InlineData(5, "0.5")]
        public void Overs_ShouldBeCalculatedCorrectly(int balls, string oversExpected) // Test method to verify that the overs are calculated correctly based on the number of balls bowled
        {
            var delivery = new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, RunsOffBat: 0); // Create a single delivery with 0 runs off the bat

            var deliveries = Enumerable.Repeat(delivery, balls); // Create a sequence of deliveries by repeating the same delivery for the specified number of balls

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20); // Call the Calculate method to process the deliveries and get the innings state

            Assert.Equal(oversExpected, state.Overs); // Assert that the calculated overs match the expected overs string
        }
    }
}
