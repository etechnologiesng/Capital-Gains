# Capital Gains Calculator

A command-line application that calculates capital gains taxes based on stock market buy/sell operations.

## Technical and Architectural Decisions

### Architecture
The solution follows a clean, layered architecture with clear separation of concerns:

- **Models/** - Data structures for operations and tax results
  - `Operation.cs` - Represents a stock market operation (buy/sell)
  - `TaxResult.cs` - Represents the calculated tax for an operation

- **Services/** - Business logic and utilities
  - `TaxCalculator.cs` - Core tax calculation logic implementing all business rules
  - `InputParser.cs` - JSON serialization/deserialization utilities

- **Program.cs** - Application entry point handling stdin/stdout

### Design Principles
- **Single Responsibility**: Each class has a focused purpose
- **Referential Transparency**: The `TaxCalculator.Calculate()` method resets state before each calculation, ensuring consistent results for the same input
- **Immutability**: Input operations are not modified during processing
- **Testability**: Services are designed to be easily unit tested

### Key Implementation Details

1. **Weighted Average Price Calculation**: Recalculated on each buy operation using the formula:
   ```
   new_average = (current_quantity × current_average + new_quantity × new_price) / (current_quantity + new_quantity)
   ```

2. **Loss Deduction**: Accumulated losses are tracked and deducted from future profits before calculating taxes.

3. **Tax Exemption**: Operations with total amount ? $20,000 are exempt from taxes (but losses are still accumulated).

4. **Decimal Precision**: Values are rounded to two decimal places using `Math.Round(..., 2)`.

## Frameworks and Libraries Used

- **System.Text.Json** (built-in): For JSON serialization/deserialization. Chosen because:
  - It's part of the .NET runtime (no external dependencies)
  - Excellent performance
  - Full support for custom property naming via `JsonPropertyName` attribute

- **xUnit** (testing): Industry-standard testing framework for .NET with excellent tooling support.

## Requirements

- .NET 9.0 SDK

## How to Compile and Run

### Using .NET CLI

```bash
# Navigate to the project directory
cd "Capital Gains"

# Build the project
dotnet build

# Run the application
dotnet run --project "Capital Gains.csproj"
```

### Using Docker

```bash
# Build the Docker image
docker build -t capital-gains .

# Run the application
docker run -i capital-gains
```

### Input/Output

The application reads JSON arrays from stdin (one per line) and outputs tax results to stdout.

**Example Input:**
```
[{"operation":"buy", "unit-cost":10.00, "quantity": 10000},{"operation":"sell", "unit-cost":20.00, "quantity": 5000}]
```

**Example Output:**
```
[{"tax":0},{"tax":10000.00}]
```

To exit, enter an empty line or press Ctrl+D (Unix) / Ctrl+Z (Windows).

You can also use input redirection:
```bash
dotnet run --project "Capital Gains.csproj" < input.txt
```

## How to Run Tests

```bash
# Run all tests
dotnet test

# Run tests with detailed output
dotnet test --verbosity normal

# Run tests with code coverage
dotnet test --collect:"XPlat Code Coverage"
```

### Test Organization

- **TaxCalculatorTests.cs** - Unit tests for the tax calculation logic (all 9 provided test cases plus edge cases)
- **InputParserTests.cs** - Unit tests for JSON parsing and serialization
- **IntegrationTests.cs** - End-to-end tests verifying the complete flow from JSON input to JSON output

## Additional Notes

1. **State Management**: Each line of input is processed independently. The calculator state is reset before processing each line, ensuring no state carries over between simulations.

2. **Error Handling**: As per requirements, the application assumes valid input and does not implement extensive error handling for malformed JSON.

3. **Number Format**: The JSON serializer outputs decimal values as numbers (e.g., `10000.00` for taxes), which is acceptable per the requirements that state trailing zeros may be removed by JSON libraries.

4. **Cross-Platform**: The application is built with .NET 9 and runs on Windows, Linux, and macOS. Docker support is included for containerized execution.
