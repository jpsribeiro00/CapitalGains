using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using Xunit;
using CapitalGains.Models;
using CapitalGains.Services;

namespace CapitalGains.Tests.Integration;

public class EndToEndTests
{
    [Fact]
    public void EndToEnd_AllCases_ProducesCorrectOutput()
    {
        // Arrange
        var input = new StringBuilder();
        input.AppendLine(@"[{""operation"":""buy"", ""unit-cost"":10.00, ""quantity"": 100},{""operation"":""sell"", ""unit-cost"":15.00, ""quantity"": 50},{""operation"":""sell"", ""unit-cost"":15.00, ""quantity"": 50}]");
        input.AppendLine(@"[{""operation"":""buy"", ""unit-cost"":10.00, ""quantity"": 10000},{""operation"":""sell"", ""unit-cost"":20.00, ""quantity"": 5000},{""operation"":""sell"", ""unit-cost"":5.00, ""quantity"": 5000}]");
        input.AppendLine(@"[{""operation"":""buy"", ""unit-cost"":10.00, ""quantity"": 10000},{""operation"":""sell"", ""unit-cost"":5.00, ""quantity"": 5000},{""operation"":""sell"", ""unit-cost"":20.00, ""quantity"": 3000}]");
        input.AppendLine();

        var calculator = new CapitalGainsTaxCalculator();

        // Act & Assert
        var lines = input.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        
        // Caso 1
        var operations1 = JsonSerializer.Deserialize<List<Operation>>(lines[0]);
        var results1 = calculator.CalculateTaxes(operations1);
        Assert.Equal(0.0m, results1[0].Tax);
        Assert.Equal(0.0m, results1[1].Tax);
        Assert.Equal(0.0m, results1[2].Tax);

        // Caso 2
        var operations2 = JsonSerializer.Deserialize<List<Operation>>(lines[1]);
        var results2 = calculator.CalculateTaxes(operations2);
        Assert.Equal(0.0m, results2[0].Tax);
        Assert.Equal(10000.0m, results2[1].Tax);
        Assert.Equal(0.0m, results2[2].Tax);

        // Caso 3
        var operations3 = JsonSerializer.Deserialize<List<Operation>>(lines[2]);
        var results3 = calculator.CalculateTaxes(operations3);
        Assert.Equal(0.0m, results3[0].Tax);
        Assert.Equal(0.0m, results3[1].Tax);
        Assert.Equal(1000.0m, results3[2].Tax);
    }

    [Fact]
    public void EndToEnd_Case8_LargeTransactions()
    {
        // Arrange
        var input = @"[{""operation"":""buy"", ""unit-cost"":10.00, ""quantity"": 10000},{""operation"":""sell"", ""unit-cost"":50.00, ""quantity"": 10000},{""operation"":""buy"", ""unit-cost"":20.00, ""quantity"": 10000},{""operation"":""sell"", ""unit-cost"":50.00, ""quantity"": 10000}]";
        
        var calculator = new CapitalGainsTaxCalculator();
        var operations = JsonSerializer.Deserialize<List<Operation>>(input);

        // Act
        var results = calculator.CalculateTaxes(operations);

        // Assert
        Assert.Equal(4, results.Count);
        Assert.Equal(0.0m, results[0].Tax);
        Assert.Equal(80000.0m, results[1].Tax);
        Assert.Equal(0.0m, results[2].Tax);
        Assert.Equal(60000.0m, results[3].Tax);
    }

    [Fact]
    public void EndToEnd_JsonSerialization_RoundTrip()
    {
        // Arrange
        var input = @"[{""operation"":""buy"", ""unit-cost"":100.00, ""quantity"": 1000}]";
        var calculator = new CapitalGainsTaxCalculator();

        // Act
        var operations = JsonSerializer.Deserialize<List<Operation>>(input);
        var results = calculator.CalculateTaxes(operations);
        
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        var output = JsonSerializer.Serialize(results, options);

        // Assert
        Assert.NotNull(output);
        Assert.Contains("tax", output);
        var deserializedResults = JsonSerializer.Deserialize<List<TaxResult>>(output);
        Assert.Single(deserializedResults);
    }

    [Fact]
    public void EndToEnd_MultipleSimulations_IndependentState()
    {
        // Arrange
        var calculator = new CapitalGainsTaxCalculator();
        var input1 = @"[{""operation"":""buy"", ""unit-cost"":10.00, ""quantity"": 100},{""operation"":""sell"", ""unit-cost"":20.00, ""quantity"": 100}]";
        var input2 = @"[{""operation"":""buy"", ""unit-cost"":10.00, ""quantity"": 100},{""operation"":""sell"", ""unit-cost"":20.00, ""quantity"": 100}]";

        // Act
        var operations1 = JsonSerializer.Deserialize<List<Operation>>(input1);
        var results1 = calculator.CalculateTaxes(operations1);
        
        var operations2 = JsonSerializer.Deserialize<List<Operation>>(input2);
        var results2 = calculator.CalculateTaxes(operations2);

        // Assert
        Assert.Equal(results1[0].Tax, results2[0].Tax);
        Assert.Equal(results1[1].Tax, results2[1].Tax);
    }

    [Fact]
    public void EndToEnd_ComplexScenario_WithMultipleLosses()
    {
        // Arrange
        var input = @"[{""operation"":""buy"", ""unit-cost"":100.00, ""quantity"": 1000},{""operation"":""sell"", ""unit-cost"":50.00, ""quantity"": 300},{""operation"":""sell"", ""unit-cost"":60.00, ""quantity"": 300},{""operation"":""sell"", ""unit-cost"":150.00, ""quantity"": 400}]";
        var calculator = new CapitalGainsTaxCalculator();

        // Act
        var operations = JsonSerializer.Deserialize<List<Operation>>(input);
        var results = calculator.CalculateTaxes(operations);

        // Assert
        Assert.Equal(4, results.Count);

        foreach (var result in results)
        {
            Assert.True(result.Tax >= 0);
        }
    }

    [Fact]
    public void EndToEnd_LargeDataset_ProcessesCorrectly()
    {
        // Arrange
        var calculator = new CapitalGainsTaxCalculator();
        var input = @"[{""operation"":""buy"", ""unit-cost"":100.00, ""quantity"": 5000}," +
                   @"{""operation"":""sell"", ""unit-cost"":110.00, ""quantity"": 1000}," +
                   @"{""operation"":""buy"", ""unit-cost"":105.00, ""quantity"": 3000}," +
                   @"{""operation"":""sell"", ""unit-cost"":120.00, ""quantity"": 2000}," +
                   @"{""operation"":""sell"", ""unit-cost"":115.00, ""quantity"": 5000}]";

        // Act
        var operations = JsonSerializer.Deserialize<List<Operation>>(input);
        var results = calculator.CalculateTaxes(operations);

        // Assert
        Assert.Equal(5, results.Count);
        Assert.All(results, r => Assert.True(r.Tax >= 0));
    }
}
