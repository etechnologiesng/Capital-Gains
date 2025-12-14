using Xunit;
using Capital_Gains.Models;
using Capital_Gains.Services;

namespace Capital_Gains.Tests;

/// <summary>
/// Unit tests for the InputParser class.
/// </summary>
public class InputParserTests
{
    [Fact]
    public void ParseOperations_ValidJson_ReturnsParsedOperations()
    {
 var json = """[{"operation":"buy", "unit-cost":10.00, "quantity": 100}]""";

      var operations = InputParser.ParseOperations(json);

        Assert.Single(operations);
   Assert.Equal("buy", operations[0].OperationType);
        Assert.Equal(10.00m, operations[0].UnitCost);
    Assert.Equal(100, operations[0].Quantity);
    }

    [Fact]
    public void ParseOperations_MultipleOperations_ReturnsAllOperations()
    {
        var json = """[{"operation":"buy", "unit-cost":10.00, "quantity": 100},{"operation":"sell", "unit-cost":15.00, "quantity": 50}]""";

     var operations = InputParser.ParseOperations(json);

        Assert.Equal(2, operations.Count);
        Assert.True(operations[0].IsBuy);
        Assert.True(operations[1].IsSell);
    }

    [Fact]
    public void ParseOperations_EmptyArray_ReturnsEmptyList()
    {
    var json = "[]";

        var operations = InputParser.ParseOperations(json);

        Assert.Empty(operations);
    }

    [Fact]
    public void SerializeResults_SingleResult_ReturnsValidJson()
    {
        var results = new List<TaxResult> { new(0m) };

        var json = InputParser.SerializeResults(results);

     Assert.Equal("""[{"tax":0}]""", json);
    }

    [Fact]
    public void SerializeResults_MultipleResults_ReturnsValidJson()
    {
        var results = new List<TaxResult>
    {
            new(0m),
        new(10000m),
 new(0m)
     };

        var json = InputParser.SerializeResults(results);

      Assert.Equal("""[{"tax":0},{"tax":10000},{"tax":0}]""", json);
    }

  [Fact]
    public void SerializeResults_DecimalValue_ReturnsProperFormat()
    {
        var results = new List<TaxResult> { new(1234.56m) };

    var json = InputParser.SerializeResults(results);

        Assert.Equal("""[{"tax":1234.56}]""", json);
    }

    [Fact]
   public void Operation_TotalAmount_CalculatedCorrectly()
    {
        var operation = new Operation
        {
  OperationType = "sell",
 UnitCost = 20.00m,
     Quantity = 5000
      };

        Assert.Equal(100000m, operation.TotalAmount);
    }

 [Fact]
    public void Operation_IsBuy_ReturnsTrue_ForBuyOperation()
    {
        var operation = new Operation { OperationType = "buy" };

 Assert.True(operation.IsBuy);
  Assert.False(operation.IsSell);
    }

 [Fact]
    public void Operation_IsSell_ReturnsTrue_ForSellOperation()
    {
    var operation = new Operation { OperationType = "sell" };

        Assert.True(operation.IsSell);
 Assert.False(operation.IsBuy);
    }
}
