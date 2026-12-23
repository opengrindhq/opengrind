class Solution {
    public int maxProfit(int[] prices, int fee) {
        int cash = 0;                  // best total so far, holding no share
        int holding = -prices[0];      // best total so far, holding one share
        for (int i = 1; i < prices.length; i++) {
            int price = prices[i];
            // Work out both moves from the totals of the day before, then update.
            int sell = holding + price - fee; // the fee is paid here, once for each trade
            int buy = cash - price;
            cash = Math.max(cash, sell);
            holding = Math.max(holding, buy);
        }
        return cash;
    }
}
