using System;
using System.Text.Json;
using CapitalGains.Models;
using CapitalGains.Services;

namespace CapitalGains;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            var line = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(line))
                break;

            var operations = JsonSerializer.Deserialize<List<Operation>>(line);
            var calculator = new CapitalGainsTaxCalculator();
            var taxResults = calculator.CalculateTaxes(operations);

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            var output = JsonSerializer.Serialize(taxResults, options);
            Console.WriteLine(output);
        }
    }
}
