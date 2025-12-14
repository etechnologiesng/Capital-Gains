using Xunit;
using Capital_Gains.Services;

namespace Capital_Gains.Tests;

/// <summary>
/// Integration tests for the Capital Gains application.
/// Tests the full flow from JSON input to JSON output.
/// </summary>
public class IntegrationTests
{
    private readonly TaxCalculator _calculator = new();

    private string ProcessInput(string jsonInput)
    {
var operations = InputParser.ParseOperations(jsonInput);
        var results = _calculator.Calculate(operations);
        return InputParser.SerializeResults(results);
    }

    [Fact]
    public void Case1_Integration()
    {
     var input = """[{"operation":"buy", "unit-cost":10.00, "quantity": 100},{"operation":"sell", "unit-cost":15.00, "quantity": 50},{"operation":"sell", "unit-cost":15.00, "quantity": 50}]""";
var expected = """[{"tax":0},{"tax":0},{"tax":0}]""";

        var result = ProcessInput(input);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Case2_Integration()
    {
        var input = """[{"operation":"buy", "unit-cost":10.00, "quantity": 10000},{"operation":"sell", "unit-cost":20.00, "quantity": 5000},{"operation":"sell", "unit-cost":5.00, "quantity": 5000}]""";
        var expected = """[{"tax":0},{"tax":10000.00},{"tax":0}]""";

        var result = ProcessInput(input);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Case3_Integration()
    {
        var input = """[{"operation":"buy", "unit-cost":10.00, "quantity": 10000},{"operation":"sell", "unit-cost":5.00, "quantity": 5000},{"operation":"sell", "unit-cost":20.00, "quantity": 3000}]""";
        var expected = """[{"tax":0},{"tax":0},{"tax":1000.00}]""";

        var result = ProcessInput(input);

        Assert.Equal(expected, result);
}

    [Fact]
    public void Case4_Integration()
    {
        var input = """[{"operation":"buy", "unit-cost":10.00, "quantity": 10000},{"operation":"buy", "unit-cost":25.00, "quantity": 5000},{"operation":"sell", "unit-cost":15.00, "quantity": 10000}]""";
        var expected = """[{"tax":0},{"tax":0},{"tax":0}]""";

        var result = ProcessInput(input);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Case5_Integration()
    {
  var input = """[{"operation":"buy", "unit-cost":10.00, "quantity": 10000},{"operation":"buy", "unit-cost":25.00, "quantity": 5000},{"operation":"sell", "unit-cost":15.00, "quantity": 10000},{"operation":"sell", "unit-cost":25.00, "quantity": 5000}]""";
        var expected = """[{"tax":0},{"tax":0},{"tax":0},{"tax":10000.00}]""";

        var result = ProcessInput(input);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Case6_Integration()
    {
        var input = """[{"operation":"buy", "unit-cost":10.00, "quantity": 10000},{"operation":"sell", "unit-cost":2.00, "quantity": 5000},{"operation":"sell", "unit-cost":20.00, "quantity": 2000},{"operation":"sell", "unit-cost":20.00, "quantity": 2000},{"operation":"sell", "unit-cost":25.00, "quantity": 1000}]""";
        var expected = """[{"tax":0},{"tax":0},{"tax":0},{"tax":0},{"tax":3000.00}]""";

        var result = ProcessInput(input);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Case7_Integration()
    {
   var input = """[{"operation":"buy", "unit-cost":10.00, "quantity": 10000},{"operation":"sell", "unit-cost":2.00, "quantity": 5000},{"operation":"sell", "unit-cost":20.00, "quantity": 2000},{"operation":"sell", "unit-cost":20.00, "quantity": 2000},{"operation":"sell", "unit-cost":25.00, "quantity": 1000},{"operation":"buy", "unit-cost":20.00, "quantity": 10000},{"operation":"sell", "unit-cost":15.00, "quantity": 5000},{"operation":"sell", "unit-cost":30.00, "quantity": 4350},{"operation":"sell", "unit-cost":30.00, "quantity": 650}]""";
        var expected = """[{"tax":0},{"tax":0},{"tax":0},{"tax":0},{"tax":3000.00},{"tax":0},{"tax":0},{"tax":3700.00},{"tax":0}]""";

        var result = ProcessInput(input);

   Assert.Equal(expected, result);
    }

    [Fact]
  public void Case8_Integration()
    {
        var input = """[{"operation":"buy", "unit-cost":10.00, "quantity": 10000},{"operation":"sell", "unit-cost":50.00, "quantity": 10000},{"operation":"buy", "unit-cost":20.00, "quantity": 10000},{"operation":"sell", "unit-cost":50.00, "quantity": 10000}]""";
        var expected = """[{"tax":0},{"tax":80000.00},{"tax":0},{"tax":60000.00}]""";

        var result = ProcessInput(input);

      Assert.Equal(expected, result);
    }

    [Fact]
    public void Case9_Integration()
    {
        var input = """[{"operation":"buy", "unit-cost": 5000.00, "quantity": 10},{"operation":"sell", "unit-cost": 4000.00, "quantity": 5},{"operation":"buy", "unit-cost": 15000.00, "quantity": 5},{"operation":"buy", "unit-cost": 4000.00, "quantity": 2},{"operation":"buy", "unit-cost": 23000.00, "quantity": 2},{"operation":"sell", "unit-cost": 20000.00, "quantity": 1},{"operation":"sell", "unit-cost": 12000.00, "quantity": 10},{"operation":"sell", "unit-cost": 15000.00, "quantity": 3}]""";
        var expected = """[{"tax":0},{"tax":0},{"tax":0},{"tax":0},{"tax":0},{"tax":0},{"tax":1000.00},{"tax":2400.00}]""";

        var result = ProcessInput(input);

        Assert.Equal(expected, result);
    }

    [Fact]
 public void MultipleIndependentLines_StateNotCarried()
 {
      // Process two independent simulations (like Case #1 + Case #2)
        var input1 = """[{"operation":"buy", "unit-cost":10.00, "quantity": 100},{"operation":"sell", "unit-cost":15.00, "quantity": 50},{"operation":"sell", "unit-cost":15.00, "quantity": 50}]""";
        var input2 = """[{"operation":"buy", "unit-cost":10.00, "quantity": 10000},{"operation":"sell", "unit-cost":20.00, "quantity": 5000},{"operation":"sell", "unit-cost":5.00, "quantity": 5000}]""";

        var result1 = ProcessInput(input1);
      var result2 = ProcessInput(input2);

  Assert.Equal("""[{"tax":0},{"tax":0},{"tax":0}]""", result1);
        Assert.Equal("""[{"tax":0},{"tax":10000.00},{"tax":0}]""", result2);
    }
}
