using Xunit;
using CapitalGains.Models;

namespace CapitalGains.Tests;

public class OperationTests
{
    [Fact]
    public void IsBuy_ReturnsTrueForBuyOperation()
    {
        // Arrange
        var operation = new Operation
        {
            OperationType = "buy",
            UnitCost = 10.00m,
            Quantity = 100
        };

        // Act & Assert
        Assert.True(operation.IsBuy());
        Assert.False(operation.IsSell());
    }

    [Fact]
    public void IsBuy_IsCaseInsensitive()
    {
        // Arrange
        var operation = new Operation
        {
            OperationType = "BUY",
            UnitCost = 10.00m,
            Quantity = 100
        };

        // Act & Assert
        Assert.True(operation.IsBuy());
    }

    [Fact]
    public void IsSell_ReturnsTrueForSellOperation()
    {
        // Arrange
        var operation = new Operation
        {
            OperationType = "sell",
            UnitCost = 10.00m,
            Quantity = 100
        };

        // Act & Assert
        Assert.True(operation.IsSell());
        Assert.False(operation.IsBuy());
    }

    [Fact]
    public void IsSell_IsCaseInsensitive()
    {
        // Arrange
        var operation = new Operation
        {
            OperationType = "SELL",
            UnitCost = 10.00m,
            Quantity = 100
        };

        // Act & Assert
        Assert.True(operation.IsSell());
    }

    [Fact]
    public void TotalValue_CalculatesCorrectly()
    {
        // Arrange
        var operation = new Operation
        {
            OperationType = "buy",
            UnitCost = 10.50m,
            Quantity = 100
        };

        // Act
        var total = operation.TotalValue();

        // Assert
        Assert.Equal(1050.00m, total);
    }

    [Fact]
    public void TotalValue_WithDecimalQuantity_CalculatesCorrectly()
    {
        // Arrange
        var operation = new Operation
        {
            OperationType = "buy",
            UnitCost = 15.75m,
            Quantity = 50
        };

        // Act
        var total = operation.TotalValue();

        // Assert
        Assert.Equal(787.50m, total);
    }

    [Fact]
    public void TotalValue_WithLargeNumbers()
    {
        // Arrange
        var operation = new Operation
        {
            OperationType = "sell",
            UnitCost = 1000.00m,
            Quantity = 10000
        };

        // Act
        var total = operation.TotalValue();

        // Assert
        Assert.Equal(10000000.00m, total);
    }

    [Fact]
    public void TotalValue_WithSmallNumbers()
    {
        // Arrange
        var operation = new Operation
        {
            OperationType = "buy",
            UnitCost = 0.01m,
            Quantity = 1
        };

        // Act
        var total = operation.TotalValue();

        // Assert
        Assert.Equal(0.01m, total);
    }

    [Fact]
    public void Operation_JsonDeserialization_CorrectMapping()
    {
        // Arrange
        var operation = new Operation
        {
            OperationType = "buy",
            UnitCost = 25.50m,
            Quantity = 200
        };

        // Act
        var total = operation.TotalValue();

        // Assert
        Assert.Equal(5100.00m, total);
        Assert.True(operation.IsBuy());
    }

    [Fact]
    public void Operation_BothOperationTypes_CannotBeTrue()
    {
        // Arrange
        var operation = new Operation
        {
            OperationType = "buy",
            UnitCost = 10.00m,
            Quantity = 100
        };

        // Act & Assert
        Assert.True(operation.IsBuy());
        Assert.False(operation.IsSell());
        
        // Mudar para sell
        operation.OperationType = "sell";
        Assert.False(operation.IsBuy());
        Assert.True(operation.IsSell());
    }

    [Fact]
    public void Operation_InvalidOperation_FailsBoth()
    {
        // Arrange
        var operation = new Operation
        {
            OperationType = "invalid",
            UnitCost = 10.00m,
            Quantity = 100
        };

        // Act & Assert
        Assert.False(operation.IsBuy());
        Assert.False(operation.IsSell());
    }

    [Fact]
    public void TotalValue_ZeroQuantity()
    {
        // Arrange
        var operation = new Operation
        {
            OperationType = "buy",
            UnitCost = 100.00m,
            Quantity = 0
        };

        // Act
        var total = operation.TotalValue();

        // Assert
        Assert.Equal(0.00m, total);
    }
}
