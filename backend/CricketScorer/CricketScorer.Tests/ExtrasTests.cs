using CricketScorer.Domain;
using static CricketScorer.Tests.DeliveryBuilder;


namespace CricketScorer.Tests
{
    public class ExtrasTests
    {
        [Fact]
        public void Wide_AddsOneRun_AndIsNotALegalBall() // A wide delivery should add one run to the total and not count as a legal ball
        {
            var deliveries = new[]
            {
                Wide() // Create a wide delivery using the DeliveryBuilder's Wide method
            };

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20); // Calculate the state of the innings after processing the deliveries, with a maximum of 20 overs. This is so we can do the assertions below to check if the wide delivery was handled correctly.

            Assert.Equal(1, state.TotalRuns); // Assert that the total runs after the wide delivery is 1
            Assert.Equal(0, state.LegalBalls); // Assert that the number of legal balls bowled is 0, since a wide delivery does not count as a legal ball

        }

        [Fact]
        public void WideAsFirstDelivery_StrikeDoesNotChange() // A wide delivery as the first delivery should not change the strike
        {
            var deliveries = new[]
            {
                Wide() 
            };

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(1, state.StrikerId);
            Assert.Equal(2, state.NonStrikerId);

        }

        [Fact]
        public void SixDots_ThenWideAtStartOfNextOver_StrikeDoesNotChange()
        {
            var dotBall = Dot(); // Create a delivery with 0 runs off the bat

            var wideBall = Wide(); // Create a delivery with a wide ball

            var deliveries = Enumerable.Repeat(dotBall, 6) // Create a sequence of deliveries by repeating the same delivery for 6 balls (a complete over)  
                                       .Append(wideBall);

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(2, state.StrikerId);
            Assert.Equal(1, state.NonStrikerId);
        }

        [Fact]
        public void WideWithTwoRunsRun_AddsPenaltyRuns_AndIsNotLegalBall() // A wide delivery with two runs run should add three runs to the total (1 for the wide and 2 for the runs run) and not count as a legal ball
        {
            var deliveries = new[]
            {
                Wide(2) // Create a wide delivery with 2 extra runs ran
            };

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(0, state.LegalBalls); 
            Assert.Equal(3, state.TotalRuns);
        }

        [Fact] 
        public void WideWithOneRunRun_BattersMustSwapStrike()
        {
            var deliveries = new[]
            {
                Wide(1)
            };

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(2, state.StrikerId);
            Assert.Equal(1, state.NonStrikerId);

        }

        [Fact]
        public void NoBalLAddsOneRun_AndIsNotALegalBall()
        {
            var deliveries = new[]
            {
                NoBall()
            };

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(1, state.TotalRuns);
            Assert.Equal(0, state.LegalBalls);

        }
    }


}
