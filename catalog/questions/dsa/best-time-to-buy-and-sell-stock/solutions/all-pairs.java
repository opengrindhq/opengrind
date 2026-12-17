class Solution {
    public int maxProfit(int[] prices) {
        int best = 0;
        int n = prices.length;
        for (int buy = 0; buy < n; buy++) {
            for (int sell = buy + 1; sell < n; sell++) {
                int profit = prices[sell] - prices[buy];
                best = Math.max(best, profit);
            }
        }
        return best;
    }
}
