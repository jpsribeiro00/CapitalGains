using Xunit;
using CapitalGains.Models;

namespace CapitalGains.Tests;

public class TradingStateTests
{
    [Fact]
    public void Constructor_InitializesWithZeroValues()
    {
        // Act
        var state = new TradingState();

        // Assert
        Assert.Equal(0m, state.WeightedAveragePrice);
        Assert.Equal(0, state.TotalShares);
        Assert.Equal(0m, state.AccumulatedLoss);
    }

    [Fact]
    public void UpdateAfterBuy_CalculatesWeightedAverageCorrectly()
    {
        // Arrange
        var state = new TradingState();

        // Act
        state.UpdateAfterBuy(10, 20.00m);
        state.UpdateAfterBuy(5, 10.00m);

        // Assert
        Assert.Equal(15, state.TotalShares);
        Assert.Equal(16.67m, state.WeightedAveragePrice);
    }

    [Fact]
    public void UpdateAfterBuy_FirstPurchase_SetsPrice()
    {
        // Arrange
        var state = new TradingState();

        // Act
        state.UpdateAfterBuy(100, 50.00m);

        // Assert
        Assert.Equal(100, state.TotalShares);
        Assert.Equal(50.00m, state.WeightedAveragePrice);
    }

    [Fact]
    public void UpdateAfterBuy_MultiplePurchases_UpdatesAverage()
    {
        // Arrange
        var state = new TradingState();

        // Act
        state.UpdateAfterBuy(100, 100.00m);
        state.UpdateAfterBuy(100, 200.00m);

        // Assert
        Assert.Equal(200, state.TotalShares);
        Assert.Equal(150.00m, state.WeightedAveragePrice);
    }

    [Fact]
    public void UpdateAfterBuy_AroundsToTwoDecimalPlaces()
    {
        // Arrange
        var state = new TradingState();

        // Act
        state.UpdateAfterBuy(3, 10.00m);
        state.UpdateAfterBuy(3, 11.00m);

        // Assert
        Assert.Equal(10.50m, state.WeightedAveragePrice);
    }

    [Fact]
    public void UpdateAfterSell_DecreasesShareCount()
    {
        // Arrange
        var state = new TradingState();
        state.UpdateAfterBuy(10, 20.00m);

        // Act
        state.UpdateAfterSell(5);

        // Assert
        Assert.Equal(5, state.TotalShares);
        Assert.Equal(20.00m, state.WeightedAveragePrice);
    }

    [Fact]
    public void UpdateAfterSell_ResetsWeightedAverageWhenAllSharesSold()
    {
        // Arrange
        var state = new TradingState();
        state.UpdateAfterBuy(10, 20.00m);

        // Act
        state.UpdateAfterSell(10);

        // Assert
        Assert.Equal(0, state.TotalShares);
        Assert.Equal(0m, state.WeightedAveragePrice);
    }

    [Fact]
    public void UpdateAfterSell_PartialSale_MaintainsPrice()
    {
        // Arrange
        var state = new TradingState();
        state.UpdateAfterBuy(100, 50.00m);

        // Act
        state.UpdateAfterSell(30);

        // Assert
        Assert.Equal(70, state.TotalShares);
        Assert.Equal(50.00m, state.WeightedAveragePrice);
    }

    [Fact]
    public void AddLoss_AccumulatesLoss()
    {
        // Arrange
        var state = new TradingState();

        // Act
        state.AddLoss(1000m);
        state.AddLoss(500m);

        // Assert
        Assert.Equal(1500m, state.AccumulatedLoss);
    }

    [Fact]
    public void AddLoss_MultipleLosses_CumulativeTotal()
    {
        // Arrange
        var state = new TradingState();

        // Act
        state.AddLoss(5000m);
        state.AddLoss(3000m);
        state.AddLoss(2000m);

        // Assert
        Assert.Equal(10000m, state.AccumulatedLoss);
    }

    [Fact]
    public void DeductLoss_CompleteLossDeduction_NoRemainingProfit()
    {
        // Arrange
        var state = new TradingState();
        state.AddLoss(2000m);

        // Act
        var remainingProfit = state.DeductLoss(1500m);

        // Assert
        Assert.Equal(0m, remainingProfit);
        Assert.Equal(500m, state.AccumulatedLoss);
    }

    [Fact]
    public void DeductLoss_PartialLossDeduction_RemainingProfit()
    {
        // Arrange
        var state = new TradingState();
        state.AddLoss(1000m);

        // Act
        var remainingProfit = state.DeductLoss(1500m);

        // Assert
        Assert.Equal(500m, remainingProfit);
        Assert.Equal(0m, state.AccumulatedLoss);
    }

    [Fact]
    public void DeductLoss_NoLossAccumulated_ReturnsFullProfit()
    {
        // Arrange
        var state = new TradingState();

        // Act
        var remainingProfit = state.DeductLoss(1000m);

        // Assert
        Assert.Equal(1000m, remainingProfit);
        Assert.Equal(0m, state.AccumulatedLoss);
    }

    [Fact]
    public void DeductLoss_ExactMatch_ZeroLossAndZeroProfit()
    {
        // Arrange
        var state = new TradingState();
        state.AddLoss(1000m);

        // Act
        var remainingProfit = state.DeductLoss(1000m);

        // Assert
        Assert.Equal(0m, remainingProfit);
        Assert.Equal(0m, state.AccumulatedLoss);
    }

    [Fact]
    public void ComplexScenario_BuysSellsAndLosses()
    {
        // Arrange
        var state = new TradingState();

        // Act
        state.UpdateAfterBuy(100, 100.00m);
        state.UpdateAfterSell(50);
        state.AddLoss(2000m);
        var profit = state.DeductLoss(3000m);

        // Assert
        Assert.Equal(50, state.TotalShares);
        Assert.Equal(100.00m, state.WeightedAveragePrice);
        Assert.Equal(1000m, profit);
        Assert.Equal(0m, state.AccumulatedLoss);
    }
}
