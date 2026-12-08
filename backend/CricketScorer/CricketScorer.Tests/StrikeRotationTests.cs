using CricketScorer.Domain;

public class StrikeRotationTests // Class name should reflect the purpose of the test
{
    [Fact] // Attribute to indicate that this is a test method
    public void SingleOffTheBat_AddsOneRun_AndSwapsStrike() // Test method name should describe the scenario being tested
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
    public void SixDotBalls_OtherBatterFacesNextOver() 
    {
        var delivery = new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, RunsOffBat: 0); // Create a delivery with 0 runs off the bat

        var deliveries = Enumerable.Repeat(delivery, 6); // Create a sequence of deliveries by repeating the same delivery for 6 balls (a complete over)

        var state = InningsCalculator.Calculate(deliveries, maxOvers: 20); // Call the Calculate method to process the deliveries and get the innings state


        Assert.Equal(2, state.StrikerId); // Assert that the striker ID is 2, indicating that the other batter faces the next over
        Assert.Equal(1, state.NonStrikerId); // Assert that the non-striker ID is 1, indicating that the original striker is now the non-striker

    }

    [Fact]
    public void FiveDotsThenSingle_StrikeReturnsToOriginalStriker()
    {
        var dotBall = new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, RunsOffBat: 0); // Create a delivery with 0 runs off the bat (dot ball)

        var singleRun = new Delivery(StrikerId: 1, NonStrikerId: 2, BowlerId: 11, RunsOffBat: 1); // Create a delivery with 1 run off the bat (single run)

        var deliveries = Enumerable.Repeat(dotBall, 5) // Create a sequence of deliveries by repeating the dot ball for 5 balls
                                   .Append(singleRun); // Append the single run delivery to the sequence of dot balls

        var state = InningsCalculator.Calculate(deliveries, maxOvers: 20);


        Assert.Equal(1, state.StrikerId); 
        Assert.Equal(2, state.NonStrikerId);
    }
}