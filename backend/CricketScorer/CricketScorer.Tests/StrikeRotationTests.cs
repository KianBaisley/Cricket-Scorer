using CricketScorer.Domain;

namespace CricketScorer.Tests
{
    public class StrikeRotationTests // Class name should reflect the purpose of the test
    {
        [Fact]
        public void SingleOffTheBat_AddsOneRun_AndSwapsStrike() // Single run off the bat should add one run to the total and swap the striker and non-striker
        {
            var deliveries = new[] // Use an array to hold the deliveries for clarity
            {
            new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, RunsOffBat: 1) // Create a delivery with 1 run off the bat
        };

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20); // Call the Calculate method to process the deliveries. (var state is for storing the result of the calculation)

            Assert.Equal(1, state.TotalRuns); // Assert that the total runs scored is 1
            Assert.Equal(2, state.StrikerId); // Assert that the striker ID is 2
            Assert.Equal(1, state.NonStrikerId); // Assert that the non-striker ID is 1

        }

        [Fact]
        public void SixDotBalls_OtherBatterFacesNextOver() // Six dot balls (no runs scored) should result in the other batter facing the next over
        {
            var dotBall = new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, RunsOffBat: 0); // Create a delivery with 0 runs off the bat

            var deliveries = Enumerable.Repeat(dotBall, 6); // Create a sequence of deliveries by repeating the same delivery for 6 balls (a complete over)

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20); // Call the Calculate method to process the deliveries and get the innings state


            Assert.Equal(2, state.StrikerId); // Assert that the striker ID is 2, indicating that the other batter faces the next over
            Assert.Equal(1, state.NonStrikerId); // Assert that the non-striker ID is 1, indicating that the original striker is now the non-striker

        }

        [Fact]
        public void FiveDotsThenSingle_StrikeReturnsToOriginalStriker() // Five dot balls followed by a single run should result in the original striker facing the next delivery
        {
            var dotBall = new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, RunsOffBat: 0); // Create a delivery with 0 runs off the bat (dot ball)

            var singleRun = new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, RunsOffBat: 1); // Create a delivery with 1 run off the bat (single run)

            var deliveries = Enumerable.Repeat(dotBall, 5) // Create a sequence of deliveries by repeating the dot ball for 5 balls
                                       .Append(singleRun); // Append the single run delivery to the sequence of dot balls

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);


            Assert.Equal(1, state.StrikerId);
            Assert.Equal(2, state.NonStrikerId);

        }

        [Fact]
        public void FiveDotsThenFour_NonStrikerFacesNextOver()
        {
            var dotBall = new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, RunsOffBat: 0); // Create a delivery with 0 runs off the bat (dot ball)

            var four = new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, RunsOffBat: 4);

            var deliveries = Enumerable.Repeat(dotBall, 5) // Create a sequence of deliveries by repeating the dot ball for 5 balls
                                       .Append(four); // Append the four run delivery to the sequence of dot balls

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(2, state.StrikerId);
            Assert.Equal(1, state.NonStrikerId);
        }

        [Fact]
        public void TwelveDotBalls_StrikeGoesBackToTheOriginalBatter()
        {
            var dotBall = new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, RunsOffBat: 0); // Create a delivery with 0 runs off the bat (dot ball)

            var deliveries = Enumerable.Repeat(dotBall, 12); // Create a sequence of deliveries by repeating the dot ball for 12 balls (two complete overs)

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(1, state.StrikerId);
            Assert.Equal(2, state.NonStrikerId);

        }
    }
}
