using System;
using System.IO;
using Xunit;

namespace SimpleDotNetApp.Tests;

public class ProgramTests
{
    [Theory]
    [InlineData(new string[] { "10", "add", "5" }, "Result: 10 add 5 = 15")]
    [InlineData(new string[] { "20", "sub", "8" }, "Result: 20 sub 8 = 12")]
    [InlineData(new string[] { "6", "mul", "7" }, "Result: 6 mul 7 = 42")]
    [InlineData(new string[] { "15", "div", "3" }, "Result: 15 div 3 = 5")]
    public void Main_WithValidArguments_OutputsCorrectResult(string[] args, string expectedOutput)
    {
        // Arrange
        using var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        // Act
        Program.Main(args);

        // Assert
        var output = stringWriter.ToString();
        Assert.Contains(expectedOutput, output);
    }

    [Fact]
    public void Main_WithInvalidOperation_OutputsErrorMessage()
    {
        // Arrange
        using var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);
        string[] args = { "10", "invalid", "5" };

        // Act
        Program.Main(args);

        // Assert
        var output = stringWriter.ToString();
        Assert.Contains("Error:", output);
    }

    [Fact]
    public void Main_WithDivisionByZero_OutputsErrorMessage()
    {
        // Arrange
        using var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);
        string[] args = { "10", "div", "0" };

        // Act
        Program.Main(args);

        // Assert
        var output = stringWriter.ToString();
        Assert.Contains("Error:", output);
    }

    [Fact]
    public void Main_WithInsufficientArguments_ShowsUsage()
    {
        // Arrange
        using var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);
        string[] args = { "10" }; // Only one argument

        // Act
        Program.Main(args);

        // Assert
        var output = stringWriter.ToString();
        Assert.Contains("Usage:", output);
        Assert.Contains("Operations:", output);
    }

    [Fact]
    public void Main_WithNoArguments_ShowsUsage()
    {
        // Arrange
        using var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);
        string[] args = Array.Empty<string>();

        // Act
        Program.Main(args);

        // Assert
        var output = stringWriter.ToString();
        Assert.Contains("Usage:", output);
        Assert.Contains("Examples:", output);
    }
}



// namespace SimpleDotNetApp.Tests;

// public class UnitTest1
// {
//     [Fact]
//     public void Test1()
//     {

//     }
// }