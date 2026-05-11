namespace ParkingLotSystem.Tests;

public class ParkkingLotTests
{
    [Fact]
    public void EnterThenExit_ValidSummary()
    {
        var output = new StringWriter();
        Console.SetOut(output);
        var parkingLotProcessor = new ParkingLotProcessor();

        parkingLotProcessor.ProccessCommand("ENTER c1");
        parkingLotProcessor.ProccessCommand("EXIT c1");
        parkingLotProcessor.GetSummary();

        string result = output.ToString();

        Assert.Contains("Total Valid Commands: 2", result);
        Assert.Contains("Total InValid Commands: 0", result);

        Console.SetOut(new StreamWriter(Console.OpenStandardOutput()));
    }

    [Fact]
    public void EnterTwiceWithoutExit_InValidSummary()
    {
        var output = new StringWriter();
        Console.SetOut(output);
        var parkingLotProcessor = new ParkingLotProcessor();

        parkingLotProcessor.ProccessCommand("ENTER c1");
        parkingLotProcessor.ProccessCommand("ENTER c1");
        parkingLotProcessor.GetSummary();

        string result = output.ToString();

        Assert.Contains("Total Valid Commands: 1", result);
        Assert.Contains("Total InValid Commands: 1", result);

        Console.SetOut(new StreamWriter(Console.OpenStandardOutput()));
    }

    [Fact]
    public void ExitWithoutEnter_InValidSummary()
    {
        var output = new StringWriter();
        Console.SetOut(output);
        var parkingLotProcessor = new ParkingLotProcessor();

        parkingLotProcessor.ProccessCommand("EXIT c1");
        parkingLotProcessor.GetSummary();

        string result = output.ToString();

        Assert.Contains("Total InValid Commands: 1", result);

        Console.SetOut(new StreamWriter(Console.OpenStandardOutput()));
    }

    [Fact]
    public void InvalidCommand_InValidSummary()
    {
        var output = new StringWriter();
        Console.SetOut(output);
        var parkingLotProcessor = new ParkingLotProcessor();

        parkingLotProcessor.ProccessCommand("enter c1");
        parkingLotProcessor.GetSummary();

        string result = output.ToString();

        Assert.Contains("Total InValid Commands: 1", result);

        Console.SetOut(new StreamWriter(Console.OpenStandardOutput()));
    }

    [Fact]
    public void SortCarsById_ValidSummary()
    {
        var output = new StringWriter();
        Console.SetOut(output);
        var parkingLotProcessor = new ParkingLotProcessor();

        parkingLotProcessor.ProccessCommand("ENTER abc");
        parkingLotProcessor.ProccessCommand("ENTER xyz");
        parkingLotProcessor.ProccessCommand("ENTER def");
        parkingLotProcessor.ProccessCommand("ENTER bcd");
        parkingLotProcessor.GetSummary();

        string[] lines = output.ToString()
         .Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal("abc", lines[7]); 
        Assert.Equal("bcd", lines[8]);
        Assert.Equal("def", lines[9]);
        Assert.Equal("xyz", lines[10]);


        Console.SetOut(new StreamWriter(Console.OpenStandardOutput()));
    }
}
