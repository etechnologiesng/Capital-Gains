using System.Text.Json.Serialization;

namespace Capital_Gains.Models;

/// <summary>
/// Represents the tax result for a single operation.
/// </summary>
public sealed class TaxResult
{
    [JsonPropertyName("tax")]
    public decimal Tax { get; set; }

    public TaxResult(decimal tax)
    {
        Tax = tax;
    }
}
