using System.Text.Json;
using Capital_Gains.Models;

namespace Capital_Gains.Services;

/// <summary>
/// Parses JSON input into operation objects.
/// </summary>
public static class InputParser
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Parses a JSON array string into a list of operations.
    /// </summary>
    /// <param name="json">The JSON string containing an array of operations.</param>
    /// <returns>A list of parsed operations.</returns>
    public static List<Operation> ParseOperations(string json)
    {
        return JsonSerializer.Deserialize<List<Operation>>(json, JsonOptions) ?? [];
    }

    /// <summary>
/// Serializes tax results to a JSON array string.
 /// </summary>
    /// <param name="results">The list of tax results to serialize.</param>
 /// <returns>A JSON string representation of the results.</returns>
    public static string SerializeResults(List<TaxResult> results)
  {
 return JsonSerializer.Serialize(results, JsonOptions);
    }
}
