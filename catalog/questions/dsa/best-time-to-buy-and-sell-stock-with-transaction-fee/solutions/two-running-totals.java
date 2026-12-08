class Solution {
    public int maxProfit(int[] prices, int fee) {
        int cash = 0;                  // best profit so far, holding no share
        int holding = -prices[0];      // best profit so far, holding one share
        for (int i = 1; i < prices.length; i++) {
            int price = prices[i];
            // Both updates use the totals from the day before. The fee is paid when selling.
            int newCash = Math.max(cash, holding + price - fee);
            holding = Math.max(holding, cash - price);
            cash = newCash;
        }
        return cash;
    }
}
