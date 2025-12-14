using System.Text.Json.Serialization;

namespace Capital_Gains.Models;

/// <summary>
/// Represents a stock market operation (buy or sell).
/// </summary>
public sealed class Operation
{
    [JsonPropertyName("operation")]
    public string OperationType { get; set; } = string.Empty;

    [JsonPropertyName("unit-cost")]
    public decimal UnitCost { get; set; }

    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }

    public bool IsBuy => OperationType.Equals("buy", StringComparison.OrdinalIgnoreCase);
    public bool IsSell => OperationType.Equals("sell", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Total amount of the operation (unit cost × quantity).
    /// </summary>
    public decimal TotalAmount => UnitCost * Quantity;
}
