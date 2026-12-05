namespace CommonConceptsCoding.Console;

/// <summary>
/// 05SlidingWindow-01BestTimeToBuyAndSellStock [Easy]
/// Calculates the best profit from buying and selling a stock once.
/// </summary>
public class BestTimeToBuyAndSellStock
{
    /// <summary>
    /// 05SlidingWindow-01BestTimeToBuyAndSellStock [Easy]
    /// Finds the maximum profit from buying on one day and selling on a later day,
    /// in a single pass that tracks the lowest price seen so far.
    /// </summary>
    /// <param name="prices">The stock price on each day.</param>
    /// <returns>The maximum profit achievable, or 0 if no profit is possible.</returns>
    public static int MaxProfit(int[] prices)
    {
        var minPrice = int.MaxValue;
        var maxProfit = 0;

        foreach (var price in prices)
        {
            minPrice = Math.Min(minPrice, price);
            maxProfit = Math.Max(maxProfit, price - minPrice);
        }

        return maxProfit;
    }
    
    /// <summary>
    /// 05SlidingWindow-01BestTimeToBuyAndSellStock [Easy]
    /// Finds the maximum profit using a sliding window, where the left pointer is the buy day
    /// and the right pointer is the sell day.
    /// </summary>
    /// <param name="prices">The stock price on each day.</param>
    /// <returns>The maximum profit achievable, or 0 if no profit is possible.</returns>
    private static int MaxProfitPointers(int[] prices)
    {
        var left = 0;
        var maxProfit = 0;

        for (int right = 1; right < prices.Length; right++)
        {
            if (right < left) left = right;
            else
                maxProfit = Math.Max(maxProfit, prices[right] - prices[left]);
        }

        return maxProfit;
    }
}
