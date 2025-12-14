using Xunit;
using Capital_Gains.Models;
using Capital_Gains.Services;

namespace Capital_Gains.Tests;

/// <summary>
/// Unit tests for the TaxCalculator class.
/// </summary>
public class TaxCalculatorTests
{
    private readonly TaxCalculator _calculator = new();

    [Fact]
    public void BuyOperation_ShouldNotPayTax()
 {
   // Arrange
   var operations = new List<Operation>
{
     new() { OperationType = "buy", UnitCost = 10.00m, Quantity = 100 }
        };

        // Act
        var results = _calculator.Calculate(operations);

        // Assert
     Assert.Single(results);
    Assert.Equal(0m, results[0].Tax);
    }

    [Fact]
    public void Case1_SellBelowThreshold_NoTax()
    {
        // Case #1: Selling below $20,000 threshold
        var operations = new List<Operation>
        {
            new() { OperationType = "buy", UnitCost = 10.00m, Quantity = 100 },
  new() { OperationType = "sell", UnitCost = 15.00m, Quantity = 50 },
 new() { OperationType = "sell", UnitCost = 15.00m, Quantity = 50 }
        };

        var results = _calculator.Calculate(operations);

        Assert.Equal(3, results.Count);
        Assert.All(results, r => Assert.Equal(0m, r.Tax));
    }

    [Fact]
    public void Case2_SellWithProfitAndLoss()
    {
        // Case #2: Profit followed by loss
        var operations = new List<Operation>
        {
     new() { OperationType = "buy", UnitCost = 10.00m, Quantity = 10000 },
            new() { OperationType = "sell", UnitCost = 20.00m, Quantity = 5000 },
   new() { OperationType = "sell", UnitCost = 5.00m, Quantity = 5000 }
        };

    var results = _calculator.Calculate(operations);

        Assert.Equal(3, results.Count);
   Assert.Equal(0m, results[0].Tax);
        Assert.Equal(10000m, results[1].Tax);
  Assert.Equal(0m, results[2].Tax);
    }

    [Fact]
    public void Case3_LossDeductedFromProfit()
    {
        // Case #3: Loss deducted from subsequent profit
        var operations = new List<Operation>
    {
       new() { OperationType = "buy", UnitCost = 10.00m, Quantity = 10000 },
   new() { OperationType = "sell", UnitCost = 5.00m, Quantity = 5000 },
            new() { OperationType = "sell", UnitCost = 20.00m, Quantity = 3000 }
      };

  var results = _calculator.Calculate(operations);

        Assert.Equal(3, results.Count);
        Assert.Equal(0m, results[0].Tax);
        Assert.Equal(0m, results[1].Tax);
 Assert.Equal(1000m, results[2].Tax);
    }

    [Fact]
    public void Case4_WeightedAveragePrice_NoProfit()
    {
        // Case #4: Weighted average price results in no profit
        var operations = new List<Operation>
        {
            new() { OperationType = "buy", UnitCost = 10.00m, Quantity = 10000 },
        new() { OperationType = "buy", UnitCost = 25.00m, Quantity = 5000 },
         new() { OperationType = "sell", UnitCost = 15.00m, Quantity = 10000 }
      };

  var results = _calculator.Calculate(operations);

        Assert.Equal(3, results.Count);
     Assert.All(results, r => Assert.Equal(0m, r.Tax));
    }

    [Fact]
    public void Case5_WeightedAveragePrice_WithProfit()
    {
        // Case #5: Weighted average price with subsequent profit
    var operations = new List<Operation>
        {
         new() { OperationType = "buy", UnitCost = 10.00m, Quantity = 10000 },
            new() { OperationType = "buy", UnitCost = 25.00m, Quantity = 5000 },
      new() { OperationType = "sell", UnitCost = 15.00m, Quantity = 10000 },
     new() { OperationType = "sell", UnitCost = 25.00m, Quantity = 5000 }
     };

    var results = _calculator.Calculate(operations);

        Assert.Equal(4, results.Count);
        Assert.Equal(0m, results[0].Tax);
        Assert.Equal(0m, results[1].Tax);
   Assert.Equal(0m, results[2].Tax);
        Assert.Equal(10000m, results[3].Tax);
    }

    [Fact]
    public void Case6_LossDeductedAcrossMultipleSells()
    {
        // Case #6: Loss deducted across multiple profitable sells
        var operations = new List<Operation>
        {
  new() { OperationType = "buy", UnitCost = 10.00m, Quantity = 10000 },
            new() { OperationType = "sell", UnitCost = 2.00m, Quantity = 5000 },
  new() { OperationType = "sell", UnitCost = 20.00m, Quantity = 2000 },
         new() { OperationType = "sell", UnitCost = 20.00m, Quantity = 2000 },
       new() { OperationType = "sell", UnitCost = 25.00m, Quantity = 1000 }
        };

        var results = _calculator.Calculate(operations);

        Assert.Equal(5, results.Count);
        Assert.Equal(0m, results[0].Tax);
     Assert.Equal(0m, results[1].Tax);
        Assert.Equal(0m, results[2].Tax);
  Assert.Equal(0m, results[3].Tax);
        Assert.Equal(3000m, results[4].Tax);
    }

    [Fact]
    public void Case7_ComplexScenario_NewBuyAfterAllSold()
    {
        // Case #7: Complex scenario with new buy after selling all
        var operations = new List<Operation>
        {
         new() { OperationType = "buy", UnitCost = 10.00m, Quantity = 10000 },
          new() { OperationType = "sell", UnitCost = 2.00m, Quantity = 5000 },
            new() { OperationType = "sell", UnitCost = 20.00m, Quantity = 2000 },
            new() { OperationType = "sell", UnitCost = 20.00m, Quantity = 2000 },
   new() { OperationType = "sell", UnitCost = 25.00m, Quantity = 1000 },
 new() { OperationType = "buy", UnitCost = 20.00m, Quantity = 10000 },
     new() { OperationType = "sell", UnitCost = 15.00m, Quantity = 5000 },
            new() { OperationType = "sell", UnitCost = 30.00m, Quantity = 4350 },
            new() { OperationType = "sell", UnitCost = 30.00m, Quantity = 650 }
        };

        var results = _calculator.Calculate(operations);

     Assert.Equal(9, results.Count);
        Assert.Equal(0m, results[0].Tax);
     Assert.Equal(0m, results[1].Tax);
        Assert.Equal(0m, results[2].Tax);
    Assert.Equal(0m, results[3].Tax);
        Assert.Equal(3000m, results[4].Tax);
        Assert.Equal(0m, results[5].Tax);
        Assert.Equal(0m, results[6].Tax);
    Assert.Equal(3700m, results[7].Tax);
        Assert.Equal(0m, results[8].Tax);
    }

    [Fact]
  public void Case8_MultipleIndependentProfits()
    {
        // Case #8: Multiple independent buy/sell cycles with profits
        var operations = new List<Operation>
   {
            new() { OperationType = "buy", UnitCost = 10.00m, Quantity = 10000 },
        new() { OperationType = "sell", UnitCost = 50.00m, Quantity = 10000 },
            new() { OperationType = "buy", UnitCost = 20.00m, Quantity = 10000 },
            new() { OperationType = "sell", UnitCost = 50.00m, Quantity = 10000 }
   };

        var results = _calculator.Calculate(operations);

        Assert.Equal(4, results.Count);
        Assert.Equal(0m, results[0].Tax);
        Assert.Equal(80000m, results[1].Tax);
 Assert.Equal(0m, results[2].Tax);
     Assert.Equal(60000m, results[3].Tax);
    }

    [Fact]
 public void Case9_HighValueStocks_ThresholdEdgeCase()
    {
// Case #9: High-value stocks with threshold edge case
      var operations = new List<Operation>
{
            new() { OperationType = "buy", UnitCost = 5000.00m, Quantity = 10 },
     new() { OperationType = "sell", UnitCost = 4000.00m, Quantity = 5 },
        new() { OperationType = "buy", UnitCost = 15000.00m, Quantity = 5 },
            new() { OperationType = "buy", UnitCost = 4000.00m, Quantity = 2 },
            new() { OperationType = "buy", UnitCost = 23000.00m, Quantity = 2 },
     new() { OperationType = "sell", UnitCost = 20000.00m, Quantity = 1 },
          new() { OperationType = "sell", UnitCost = 12000.00m, Quantity = 10 },
      new() { OperationType = "sell", UnitCost = 15000.00m, Quantity = 3 }
        };

        var results = _calculator.Calculate(operations);

        Assert.Equal(8, results.Count);
        Assert.Equal(0m, results[0].Tax);
        Assert.Equal(0m, results[1].Tax);
   Assert.Equal(0m, results[2].Tax);
        Assert.Equal(0m, results[3].Tax);
Assert.Equal(0m, results[4].Tax);
     Assert.Equal(0m, results[5].Tax);
        Assert.Equal(1000m, results[6].Tax);
        Assert.Equal(2400m, results[7].Tax);
    }

  [Fact]
    public void StateIsReset_BetweenCalculations()
    {
     // Verify state is reset between independent calculations
        var operations1 = new List<Operation>
        {
       new() { OperationType = "buy", UnitCost = 10.00m, Quantity = 10000 },
            new() { OperationType = "sell", UnitCost = 5.00m, Quantity = 5000 }
        };

   var operations2 = new List<Operation>
        {
   new() { OperationType = "buy", UnitCost = 10.00m, Quantity = 10000 },
         new() { OperationType = "sell", UnitCost = 20.00m, Quantity = 5000 }
        };

        var results1 = _calculator.Calculate(operations1);
        var results2 = _calculator.Calculate(operations2);

        // Second calculation should not be affected by first
        Assert.Equal(10000m, results2[1].Tax);
    }

    [Fact]
    public void WeightedAveragePrice_IsRoundedToTwoDecimals()
    {
   // Test rounding: (10 x 20.00 + 5 x 10.00) / 15 = 16.666... should be 16.67
        var operations = new List<Operation>
        {
new() { OperationType = "buy", UnitCost = 20.00m, Quantity = 10 },
            new() { OperationType = "buy", UnitCost = 10.00m, Quantity = 5 },
   new() { OperationType = "sell", UnitCost = 16.67m, Quantity = 15 }
        };

      var results = _calculator.Calculate(operations);

        // Selling at exactly the weighted average price should result in no profit
        Assert.Equal(0m, results[2].Tax);
    }
}
