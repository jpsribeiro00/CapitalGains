namespace CapitalGains.Models
{
    public class TradingState
    {
        public decimal WeightedAveragePrice { get; set; }
        public int TotalShares { get; set; }
        public decimal AccumulatedLoss { get; set; }

        public TradingState()
        {
            WeightedAveragePrice = 0m;
            TotalShares = 0;
            AccumulatedLoss = 0m;
        }

        public void UpdateAfterBuy(int quantity, decimal unitCost)
        {
            var currentTotal = WeightedAveragePrice * TotalShares;
            var newPurchaseTotal = unitCost * quantity;
            var newTotalShares = TotalShares + quantity;

            if (newTotalShares > 0)
            {
                WeightedAveragePrice = (currentTotal + newPurchaseTotal) / newTotalShares;
                WeightedAveragePrice = Math.Round(WeightedAveragePrice, 2);
            }

            TotalShares = newTotalShares;
        }

        public void UpdateAfterSell(int quantity)
        {
            TotalShares -= quantity;

            if (TotalShares == 0)
            {
                WeightedAveragePrice = 0m;
            }
        }

        public void AddLoss(decimal loss)
        {
            AccumulatedLoss += loss;
        }

        public decimal DeductLoss(decimal profit)
        {
            if (AccumulatedLoss <= 0)
                return profit;

            if (profit <= AccumulatedLoss)
            {
                AccumulatedLoss -= profit;
                return 0m;
            }

            var remainingProfit = profit - AccumulatedLoss;
            AccumulatedLoss = 0m;
            return remainingProfit;
        }
    }
}
