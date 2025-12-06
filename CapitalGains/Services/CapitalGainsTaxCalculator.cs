using CapitalGains.Models;

namespace CapitalGains.Services;

public class CapitalGainsTaxCalculator
{
    private const decimal TaxRate = 0.20m;
    private const decimal TaxExemptionThreshold = 20000m;

    public List<TaxResult> CalculateTaxes(List<Operation> operations)
    {
        var results = new List<TaxResult>();
        var state = new TradingState();

        foreach (var operation in operations)
        {
            var tax = ProcessOperation(operation, state);
            results.Add(new TaxResult(tax));
        }

        return results;
    }

    private decimal ProcessOperation(Operation operation, TradingState state)
    {
        if (operation.IsBuy())
            return ProcessBuyOperation(operation, state);

        if (operation.IsSell())
            return ProcessSellOperation(operation, state);

        return 0m;
    }

    private decimal ProcessBuyOperation(Operation operation, TradingState state)
    {
        state.UpdateAfterBuy(operation.Quantity, operation.UnitCost);
        return 0m;
    }

    private decimal ProcessSellOperation(Operation operation, TradingState state)
    {
        var totalOperationValue = operation.TotalValue();
        var totalCost = state.WeightedAveragePrice * operation.Quantity;
        var profitOrLoss = totalOperationValue - totalCost;

        state.UpdateAfterSell(operation.Quantity);

        if (profitOrLoss < 0)
        {
            state.AddLoss(Math.Abs(profitOrLoss));
            return 0m;
        }

        if (totalOperationValue <= TaxExemptionThreshold)
            return 0m;

        var taxableProfit = state.DeductLoss(profitOrLoss);

        if (taxableProfit <= 0)
            return 0m;

        return Math.Round(taxableProfit * TaxRate, 2);
    }
}
