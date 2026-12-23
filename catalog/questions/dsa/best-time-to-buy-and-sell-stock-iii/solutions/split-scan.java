class Solution {
    // The buy day and sell day of the best single trade among days first to last, both included.
    private int[] bestTrade(int[] prices, int first, int last) {
        int buy = first, sell = first, lowest = first;
        for (int day = first; day <= last; day++) {
            if (prices[day] < prices[lowest]) lowest = day;
            if (prices[day] - prices[lowest] > prices[sell] - prices[buy]) {
                buy = lowest;
                sell = day;
            }
        }
        return new int[] {buy, sell};
    }

    public int maxProfit(int[] prices) {
        int bestTotal = 0;
        for (int split = 0; split < prices.length; split++) {
            int[] leftTrade = bestTrade(prices, 0, split);
            int[] rightTrade = bestTrade(prices, split, prices.length - 1);
            int left = prices[leftTrade[1]] - prices[leftTrade[0]];
            int right = prices[rightTrade[1]] - prices[rightTrade[0]];
            int total = left + right;
            bestTotal = Math.max(bestTotal, total);
        }
        return bestTotal;
    }
}
