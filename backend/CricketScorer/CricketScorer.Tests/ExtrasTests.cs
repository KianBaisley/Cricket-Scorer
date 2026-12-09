using CricketScorer.Domain;

namespace CricketScorer.Tests
{
    public class ExtrasTests
    {
        [Fact]
        public void Wide_AddsOneRun_AndIsNotALegalBall()
        {
            var deliveries = new[]
            {
                new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, Extra: ExtraType.Wide)
            };

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(1, state.TotalRuns);
            Assert.Equal(0, state.LegalBalls);

        }

        [Fact]
        public void WideAsFirstDelivery_StrikeDoesNotChange()
        {
            var deliveries = new[]
            {
                new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, Extra: ExtraType.Wide)
            };

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(1, state.StrikerId);
            Assert.Equal(2, state.NonStrikerId);

        }

        [Fact]
        public void SixDots_ThenWideAtStartOfNextOver_StrikeDoesNotChange()
        {
            var dotBall = new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, RunsOffBat: 0); // Create a delivery with 0 runs off the bat

            var wideBall = new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, Extra:ExtraType.Wide); // Create a delivery with a wide ball

            var deliveries = Enumerable.Repeat(dotBall, 6) 
                                       .Append(wideBall);

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(2, state.StrikerId);
            Assert.Equal(1, state.NonStrikerId);
        }
    }


}
