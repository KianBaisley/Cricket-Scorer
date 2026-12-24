using CricketScorer.Domain;
using System.Net.WebSockets;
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
                Wide(1) // Create a wide delivery with 1 extra run ran
            };

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(2, state.StrikerId);
            Assert.Equal(1, state.NonStrikerId);

        }

        [Fact]
        public void NoBallAddsOneRun_AndIsNotALegalBall() 
        {
            var deliveries = new[] 
            {
                NoBall() // Create a no-ball delivery using the DeliveryBuilder's NoBall method
            };

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(1, state.TotalRuns);
            Assert.Equal(0, state.LegalBalls);

        }

        [Fact]
        public void NoBallPlusFourOffTheBat_ShouldAddUptoFiveRuns()
        {
            var deliveries = new[]
            {
                NoBall(batRuns: 4) // Create a no-ball delivery with 4 runs off the bat using the DeliveryBuilder's NoBall method
            };

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(5, state.TotalRuns); // (1 for the no-ball and 4 for the runs off the bat)
            Assert.Equal(0, state.LegalBalls); // A no-ball does not count as a legal ball
            Assert.Equal(1, state.StrikerId);  
            Assert.Equal(2, state.NonStrikerId);

        }

        [Fact]
        public void NoBallPlusOneRunOffTheBat_ShouldAddUpToTwoRuns()
        {
            var deliveries = new[]
            {
                NoBall(batRuns: 1) // Create a no-ball delivery with 1 run off the bat using the DeliveryBuilder's NoBall method
            };

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(2, state.TotalRuns); // (1 for the no-ball and 1 for the runs off the bat)
            Assert.Equal(0, state.LegalBalls);
            Assert.Equal(2, state.StrikerId);
            Assert.Equal(1, state.NonStrikerId);
        }

        [Fact]
        public void SixDotsThenANoBall_StrikeRemainsTheSame()
        {
            var dotBall = Dot(); 

            var noBall = NoBall(); 

            var deliveries = Enumerable.Repeat(dotBall, 6)
                                       .Append(noBall); // Create a sequence of deliveries by repeating the same delivery for 6 balls (a complete over) and then appending a no-ball delivery

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(2, state.StrikerId); 
            Assert.Equal(1, state.NonStrikerId);
        }

        [Fact]
        public void ByeOfTwo_AddsTwoRuns_CountsAsLegalBall_StrikeRemainsTheSame()
        {
            var deliveries = new[]
            {
                Bye(runs: 2) // Create a bye delivery with 2 runs using the DeliveryBuilder's Bye method
            };

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(2, state.TotalRuns);
            Assert.Equal(1, state.LegalBalls);
            Assert.Equal(1, state.StrikerId);
            Assert.Equal(2, state.NonStrikerId);
        }

        [Fact]
        public void LegByeOfTwo_AddsTwoRuns_CountsAsLegalBall_StrikeRemainsTheSame()
        {
            var deliveries = new[]
            {
                LegBye(runs: 2) // Create a leg bye delivery with 2 runs using the DeliveryBuilder's Bye method
            };

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(2, state.TotalRuns);
            Assert.Equal(1, state.LegalBalls);
            Assert.Equal(1, state.StrikerId);
            Assert.Equal(2, state.NonStrikerId);
        }

        [Fact]
        public void ByeOffOne_AddsOneRuns_CountsAsLegalBall_BattersSwapStrike()
        {
            var deliveries = new[]
            {
                Bye(runs: 1) // Create a bye delivery with 1 runs using the DeliveryBuilder's Bye method
            };

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(1, state.TotalRuns);
            Assert.Equal(1, state.LegalBalls);
            Assert.Equal(2, state.StrikerId);
            Assert.Equal(1, state.NonStrikerId); 
        }

        [Fact]
        public void FiveDotsThenABye_StrikeRemainsToOriginalStriker()
        {
            var dotBall = Dot();

            var bye = Bye(runs: 1);

            var deliveries = Enumerable.Repeat(dotBall, 5).Append(bye);

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(1, state.StrikerId);
            Assert.Equal(2, state.NonStrikerId);
        }

        [Fact]
        public void WideInOver_OverStillNeedsSixLegalBalls_AndEndsOnSixthLegalBall()
        {
            var dotBall = Dot();

            var wideBall = Wide();

            var deliveries = Enumerable.Repeat(dotBall, 5)
                                       .Append(wideBall)
                                       .Append(dotBall);

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(6, state.LegalBalls);
            Assert.Equal("1.0", state.Overs);
            Assert.Equal(2, state.StrikerId);
            Assert.Equal(1, state.NonStrikerId);
        }

        [Fact]
        public void WideOfTwo_AllThreeRunsCountAsWides()
        {
            var deliveries = new[]
            {
                Wide(2)
            };

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(3, state.Wides);
        }

        [Fact]
        public void NoBallWithFourOffTheBat_OnlyThePenaltyCountsAsANoBall()
        {
            var deliveries = new[]
            {
                NoBall(batRuns: 4)
            };

            var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);

            Assert.Equal(1, state.NoBalls);
            Assert.Equal(5, state.TotalRuns);
        }


    }


}
