using Capital_Gains.Services;

namespace Capital_Gains;

internal class Program
{
    static void Main(string[] args)
    {
      var taxCalculator = new TaxCalculator();
 string? line;

        while ((line = Console.ReadLine()) != null && !string.IsNullOrWhiteSpace(line))
        {
  var operations = InputParser.ParseOperations(line);
  var results = taxCalculator.Calculate(operations);
            var output = InputParser.SerializeResults(results);
      Console.WriteLine(output);
        }
    }
}
