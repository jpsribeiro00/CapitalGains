using Xunit;
using CapitalGains.Models;
using CapitalGains.Services;
using System.Collections.Generic;

namespace CapitalGains.Tests;

public class CapitalGainsTaxCalculatorTests
{
    /// <summary>
    /// Caso #1: Operações pequenas sem imposto devido ao limite de isenção
    /// Todas as operações estão abaixo de R$ 20.000, portanto isentas de imposto
    /// </summary>
    [Fact]
    public void Case1_SmallOperations_NoTaxDueToThreshold()
    {
        // Arrange
        var operations = new List<Operation>
        {
            new() { OperationType = "buy", UnitCost = 10.00m, Quantity = 100 },
            new() { OperationType = "sell", UnitCost = 15.00m, Quantity = 50 },
            new() { OperationType = "sell", UnitCost = 15.00m, Quantity = 50 }
        };

        var calculator = new CapitalGainsTaxCalculator();

        // Act
        var results = calculator.CalculateTaxes(operations);

        // Assert
        Assert.Equal(3, results.Count);
        Assert.Equal(0.0m, results[0].Tax);
        Assert.Equal(0.0m, results[1].Tax);
        Assert.Equal(0.0m, results[2].Tax);
    }

    /// <summary>
    /// Caso #2: Operações com lucro e prejuízo
    /// Primeira venda com lucro (acima do limite) paga imposto
    /// Segunda venda com prejuízo não paga imposto
    /// </summary>
    [Fact]
    public void Case2_ProfitAndLoss_TaxesAndNoTaxes()
    {
        // Arrange
        var operations = new List<Operation>
        {
            new() { OperationType = "buy", UnitCost = 10.00m, Quantity = 10000 },
            new() { OperationType = "sell", UnitCost = 20.00m, Quantity = 5000 },
            new() { OperationType = "sell", UnitCost = 5.00m, Quantity = 5000 }
        };

        var calculator = new CapitalGainsTaxCalculator();

        // Act
        var results = calculator.CalculateTaxes(operations);

        // Assert
        Assert.Equal(3, results.Count);
        Assert.Equal(0.0m, results[0].Tax);
        Assert.Equal(10000.0m, results[1].Tax);
        Assert.Equal(0.0m, results[2].Tax);
    }

    /// <summary>
    /// Caso #3: Dedução de prejuízo acumulado
    /// Segunda venda com prejuízo acumula loss
    /// Terceira venda com lucro deduz o prejuízo anterior antes de calcular imposto
    /// </summary>
    [Fact]
    public void Case3_LossDeduction_TaxAfterDeduction()
    {
        // Arrange
        var operations = new List<Operation>
        {
            new() { OperationType = "buy", UnitCost = 10.00m, Quantity = 10000 },
            new() { OperationType = "sell", UnitCost = 5.00m, Quantity = 5000 },
            new() { OperationType = "sell", UnitCost = 20.00m, Quantity = 3000 }
        };

        var calculator = new CapitalGainsTaxCalculator();

        // Act
        var results = calculator.CalculateTaxes(operations);

        // Assert
        Assert.Equal(3, results.Count);
        Assert.Equal(0.0m, results[0].Tax);
        Assert.Equal(0.0m, results[1].Tax);
        Assert.Equal(1000.0m, results[2].Tax);
    }

    /// <summary>
    /// Caso #4: Média ponderada sem lucro nem prejuízo
    /// Duas compras com preços diferentes, uma venda pelo preço médio
    /// Resultado: sem lucro nem prejuízo, sem imposto
    /// </summary>
    [Fact]
    public void Case4_WeightedAverage_NoProfit()
    {
        // Arrange
        var operations = new List<Operation>
        {
            new() { OperationType = "buy", UnitCost = 10.00m, Quantity = 10000 },
            new() { OperationType = "buy", UnitCost = 25.00m, Quantity = 5000 },
            new() { OperationType = "sell", UnitCost = 15.00m, Quantity = 10000 }
        };

        var calculator = new CapitalGainsTaxCalculator();

        // Act
        var results = calculator.CalculateTaxes(operations);

        // Assert
        Assert.Equal(3, results.Count);
        Assert.Equal(0.0m, results[0].Tax);
        Assert.Equal(0.0m, results[1].Tax);
        Assert.Equal(0.0m, results[2].Tax);
    }

    /// <summary>
    /// Caso #5: Média ponderada com lucro subsequente
    /// Duas compras com preços diferentes, venda sem lucro, venda com lucro
    /// </summary>
    [Fact]
    public void Case5_WeightedAverage_WithProfit()
    {
        // Arrange
        var operations = new List<Operation>
        {
            new() { OperationType = "buy", UnitCost = 10.00m, Quantity = 10000 },
            new() { OperationType = "buy", UnitCost = 25.00m, Quantity = 5000 },
            new() { OperationType = "sell", UnitCost = 15.00m, Quantity = 10000 },
            new() { OperationType = "sell", UnitCost = 25.00m, Quantity = 5000 }
        };

        var calculator = new CapitalGainsTaxCalculator();

        // Act
        var results = calculator.CalculateTaxes(operations);

        // Assert
        Assert.Equal(4, results.Count);
        Assert.Equal(0.0m, results[0].Tax);
        Assert.Equal(0.0m, results[1].Tax);
        Assert.Equal(0.0m, results[2].Tax);
        Assert.Equal(10000.0m, results[3].Tax);
    }

    /// <summary>
    /// Caso #6: Dedução complexa de prejuízos múltiplos
    /// Múltiplas vendas com prejuízos que precisam ser deduzidos progressivamente
    /// </summary>
    [Fact]
    public void Case6_ComplexLossDeduction()
    {
        // Arrange
        var operations = new List<Operation>
        {
            new() { OperationType = "buy", UnitCost = 10.00m, Quantity = 10000 },
            new() { OperationType = "sell", UnitCost = 2.00m, Quantity = 5000 },
            new() { OperationType = "sell", UnitCost = 20.00m, Quantity = 2000 },
            new() { OperationType = "sell", UnitCost = 20.00m, Quantity = 2000 },
            new() { OperationType = "sell", UnitCost = 25.00m, Quantity = 1000 }
        };

        var calculator = new CapitalGainsTaxCalculator();

        // Act
        var results = calculator.CalculateTaxes(operations);

        // Assert
        Assert.Equal(5, results.Count);
        Assert.Equal(0.0m, results[0].Tax);
        Assert.Equal(0.0m, results[1].Tax);
        Assert.Equal(0.0m, results[2].Tax);
        Assert.Equal(0.0m, results[3].Tax);
        Assert.Equal(3000.0m, results[4].Tax);
    }

    /// <summary>
    /// Caso #8: Operações grandes com impostos significativos
    /// Operações com valores muito acima do limite de isenção
    /// </summary>
    [Fact]
    public void Case8_LargeOperations()
    {
        // Arrange
        var operations = new List<Operation>
        {
            new() { OperationType = "buy", UnitCost = 10.00m, Quantity = 10000 },
            new() { OperationType = "sell", UnitCost = 50.00m, Quantity = 10000 },
            new() { OperationType = "buy", UnitCost = 20.00m, Quantity = 10000 },
            new() { OperationType = "sell", UnitCost = 50.00m, Quantity = 10000 }
        };

        var calculator = new CapitalGainsTaxCalculator();

        // Act
        var results = calculator.CalculateTaxes(operations);

        // Assert
        Assert.Equal(4, results.Count);
        Assert.Equal(0.0m, results[0].Tax);
        Assert.Equal(80000.0m, results[1].Tax);
        Assert.Equal(0.0m, results[2].Tax);
        Assert.Equal(60000.0m, results[3].Tax);
    }

    /// <summary>
    /// Cenário adicional: Venda exatamente no limite de isenção
    /// Uma venda com valor total exatamente igual a R$ 20.000,00 deve ser isenta
    /// </summary>
    [Fact]
    public void AdditionalCase_ExactThreshold_NoTax()
    {
        // Arrange
        var operations = new List<Operation>
        {
            new() { OperationType = "buy", UnitCost = 100.00m, Quantity = 100 },
            new() { OperationType = "sell", UnitCost = 200.00m, Quantity = 100 }
        };

        var calculator = new CapitalGainsTaxCalculator();

        // Act
        var results = calculator.CalculateTaxes(operations);

        // Assert
        Assert.Equal(2, results.Count);
        Assert.Equal(0.0m, results[0].Tax);
        Assert.Equal(0.0m, results[1].Tax);
    }

    /// <summary>
    /// Cenário adicional: Venda um centavo acima do limite
    /// Uma venda com valor total R$ 20.000,01 deve pagar imposto
    /// </summary>
    [Fact]
    public void AdditionalCase_AboveThreshold_PaysTax()
    {
        // Arrange
        var operations = new List<Operation>
        {
            new() { OperationType = "buy", UnitCost = 100.00m, Quantity = 100 },
            new() { OperationType = "sell", UnitCost = 200.01m, Quantity = 100 }
        };

        var calculator = new CapitalGainsTaxCalculator();

        // Act
        var results = calculator.CalculateTaxes(operations);

        // Assert
        Assert.Equal(2, results.Count);
        Assert.Equal(0.0m, results[0].Tax);
        Assert.True(results[1].Tax > 0);
    }

    /// <summary>
    /// Cenário adicional: Múltiplas compras e uma venda com preço médio
    /// Testa o cálculo correto do preço médio ponderado com múltiplas aquisições
    /// </summary>
    [Fact]
    public void AdditionalCase_MultipleAcquisitions_WeightedAverage()
    {
        // Arrange
        var operations = new List<Operation>
        {
            new() { OperationType = "buy", UnitCost = 100.00m, Quantity = 100 },
            new() { OperationType = "buy", UnitCost = 150.00m, Quantity = 100 },
            new() { OperationType = "buy", UnitCost = 200.00m, Quantity = 100 },
            new() { OperationType = "sell", UnitCost = 150.00m, Quantity = 300 }
        };

        var calculator = new CapitalGainsTaxCalculator();

        // Act
        var results = calculator.CalculateTaxes(operations);

        // Assert
        Assert.Equal(4, results.Count);
        Assert.Equal(0.0m, results[0].Tax);
        Assert.Equal(0.0m, results[1].Tax);
        Assert.Equal(0.0m, results[2].Tax);
        Assert.Equal(0.0m, results[3].Tax);
    }

    /// <summary>
    /// Cenário adicional: Venda com prejuízo parcial acumulado
    /// Prejuízo é menor que o lucro, então deduz parcialmente
    /// </summary>
    [Fact]
    public void AdditionalCase_PartialLossDeduction()
    {
        // Arrange
        var operations = new List<Operation>
        {
            new() { OperationType = "buy", UnitCost = 100.00m, Quantity = 1000 },
            new() { OperationType = "sell", UnitCost = 50.00m, Quantity = 500 },
            new() { OperationType = "sell", UnitCost = 200.00m, Quantity = 500 }
        };

        var calculator = new CapitalGainsTaxCalculator();

        // Act
        var results = calculator.CalculateTaxes(operations);

        // Assert
        Assert.Equal(3, results.Count);
        Assert.Equal(0.0m, results[0].Tax);
        Assert.Equal(0.0m, results[1].Tax);
        Assert.Equal(5000.0m, results[2].Tax); // (50.000 - 25.000) * 0.20 = 5.000
    }

    /// <summary>
    /// Cenário adicional: Reset de preço médio após venda total
    /// Quando todas as ações são vendidas, o preço médio deve ser resetado
    /// </summary>
    [Fact]
    public void AdditionalCase_ResetAverageAfterFullSale()
    {
        // Arrange
        var operations = new List<Operation>
        {
            new() { OperationType = "buy", UnitCost = 100.00m, Quantity = 100 },
            new() { OperationType = "sell", UnitCost = 150.00m, Quantity = 100 },
            new() { OperationType = "buy", UnitCost = 200.00m, Quantity = 100 },
            new() { OperationType = "sell", UnitCost = 200.00m, Quantity = 100 }
        };

        var calculator = new CapitalGainsTaxCalculator();

        // Act
        var results = calculator.CalculateTaxes(operations);

        // Assert
        Assert.Equal(4, results.Count);
        Assert.Equal(0.0m, results[0].Tax);
        Assert.Equal(0.0m, results[1].Tax);
        Assert.Equal(0.0m, results[2].Tax);
        Assert.Equal(0.0m, results[3].Tax);
    }

    /// <summary>
    /// Cenário adicional: Venda parcial de ações com manutenção de média
    /// Vende apenas parte das ações, preço médio se mantém
    /// </summary>
    [Fact]
    public void AdditionalCase_PartialSale_MaintainsAverage()
    {
        // Arrange
        var operations = new List<Operation>
        {
            new() { OperationType = "buy", UnitCost = 100.00m, Quantity = 100 },
            new() { OperationType = "sell", UnitCost = 150.00m, Quantity = 50 },
            new() { OperationType = "sell", UnitCost = 150.00m, Quantity = 50 }
        };

        var calculator = new CapitalGainsTaxCalculator();

        // Act
        var results = calculator.CalculateTaxes(operations);

        // Assert
        Assert.Equal(3, results.Count);
        Assert.Equal(0.0m, results[0].Tax);
        Assert.Equal(0.0m, results[1].Tax);
        Assert.Equal(0.0m, results[2].Tax);
    }

    /// <summary>
    /// Cenário adicional: Operação com prejuízo total acumulado
    /// Todas as vendas têm prejuízo, nenhuma delas paga imposto
    /// </summary>
    [Fact]
    public void AdditionalCase_AllLosses_NoTax()
    {
        // Arrange
        var operations = new List<Operation>
        {
            new() { OperationType = "buy", UnitCost = 100.00m, Quantity = 1000 },
            new() { OperationType = "sell", UnitCost = 80.00m, Quantity = 500 },
            new() { OperationType = "sell", UnitCost = 70.00m, Quantity = 500 }
        };

        var calculator = new CapitalGainsTaxCalculator();

        // Act
        var results = calculator.CalculateTaxes(operations);

        // Assert
        Assert.Equal(3, results.Count);
        Assert.Equal(0.0m, results[0].Tax);
        Assert.Equal(0.0m, results[1].Tax);
        Assert.Equal(0.0m, results[2].Tax);
    }

    /// <summary>
    /// Cenário adicional: Operação com deduções progressivas de prejuízos
    /// Múltiplos prejuízos deduzidos de um único lucro grande
    /// </summary>
    [Fact]
    public void AdditionalCase_ProgressiveLossDeductions()
    {
        // Arrange
        var operations = new List<Operation>
        {
            new() { OperationType = "buy", UnitCost = 100.00m, Quantity = 1000 },
            new() { OperationType = "sell", UnitCost = 80.00m, Quantity = 300 },
            new() { OperationType = "sell", UnitCost = 90.00m, Quantity = 300 },
            new() { OperationType = "sell", UnitCost = 150.00m, Quantity = 400 }
        };

        var calculator = new CapitalGainsTaxCalculator();

        // Act
        var results = calculator.CalculateTaxes(operations);

        // Assert
        Assert.Equal(4, results.Count);
        Assert.Equal(0.0m, results[0].Tax);
        Assert.Equal(0.0m, results[1].Tax);
        Assert.Equal(0.0m, results[2].Tax);
        Assert.Equal(2200.0m, results[3].Tax);
    }
}
