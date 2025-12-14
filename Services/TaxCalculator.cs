using Capital_Gains.Models;

namespace Capital_Gains.Services;

/// <summary>
/// Calculates capital gains taxes for stock market operations.
/// </summary>
public sealed class TaxCalculator
{
    private const decimal TaxRate = 0.20m;
    private const decimal TaxExemptionThreshold = 20000.00m;

    private decimal _weightedAveragePrice;
    private int _currentStockQuantity;
    private decimal _accumulatedLoss;

  /// <summary>
    /// Processes a list of operations and calculates taxes for each.
    /// </summary>
    /// <param name="operations">The list of stock operations to process.</param>
    /// <returns>A list of tax results corresponding to each operation.</returns>
    public List<TaxResult> Calculate(List<Operation> operations)
    {
    ResetState();
        var results = new List<TaxResult>(operations.Count);

        foreach (var operation in operations)
        {
            var tax = ProcessOperation(operation);
  results.Add(new TaxResult(tax));
        }

        return results;
    }

    private void ResetState()
    {
        _weightedAveragePrice = 0m;
        _currentStockQuantity = 0;
    _accumulatedLoss = 0m;
    }

    private decimal ProcessOperation(Operation operation)
    {
 if (operation.IsBuy)
        {
            ProcessBuy(operation);
          return 0m;
        }

  if (operation.IsSell)
        {
       return ProcessSell(operation);
        }

        return 0m;
    }

    private void ProcessBuy(Operation operation)
    {
        // Calculate new weighted average price
// Formula: ((current-stock-quantity * weighted-average-price) + (new-stock-quantity * new-price)) / (current-stock-quantity + new-stock-quantity)
        var totalCurrentValue = _currentStockQuantity * _weightedAveragePrice;
        var newPurchaseValue = operation.Quantity * operation.UnitCost;
        var totalQuantity = _currentStockQuantity + operation.Quantity;

        if (totalQuantity > 0)
        {
     _weightedAveragePrice = Math.Round((totalCurrentValue + newPurchaseValue) / totalQuantity, 2);
    }

        _currentStockQuantity = totalQuantity;
    }

    private decimal ProcessSell(Operation operation)
    {
        var profitOrLoss = (operation.UnitCost - _weightedAveragePrice) * operation.Quantity;
      
        // Update stock quantity
        _currentStockQuantity -= operation.Quantity;

        // If it's a loss, accumulate it (regardless of total amount threshold)
        if (profitOrLoss < 0)
        {
   _accumulatedLoss += Math.Abs(profitOrLoss);
         return 0m;
        }

        // Check if total amount is exempt from taxes (but losses are still deducted)
  if (operation.TotalAmount <= TaxExemptionThreshold)
        {
            return 0m;
}

        // Calculate taxable profit after deducting accumulated losses
     var taxableProfit = profitOrLoss - _accumulatedLoss;

        if (taxableProfit <= 0)
        {
     // Update remaining loss (deduct the profit portion used)
     _accumulatedLoss = Math.Abs(taxableProfit);
      return 0m;
        }

     // Reset accumulated loss as it's been fully used
        _accumulatedLoss = 0m;

   // Calculate and return tax (20% of taxable profit)
 var tax = Math.Round(taxableProfit * TaxRate, 2);
        return tax;
    }
}
