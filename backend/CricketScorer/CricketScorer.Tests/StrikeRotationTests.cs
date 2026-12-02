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
}