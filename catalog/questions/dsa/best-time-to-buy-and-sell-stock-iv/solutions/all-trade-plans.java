class Solution {
    private int[] prices;
    private int best;

    public int maxProfit(int k, int[] prices) {
        this.prices = prices;
        best = 0;
        tryFrom(0, k, 0);
        return best;
    }

    private void tryFrom(int start, int tradesLeft, int total) {
        best = Math.max(best, total);
        int daysLeft = prices.length - start;
        if (tradesLeft == 0 || daysLeft < 2) return; // a trade needs two days
        for (int buyDay = start; buyDay < prices.length; buyDay++) {
            for (int sellDay = buyDay + 1; sellDay < prices.length; sellDay++) {
                int buy = prices[buyDay], sell = prices[sellDay];
                int gain = sell - buy;
                if (gain > 0) {
                    int after = total + gain;
                    tryFrom(sellDay + 1, tradesLeft - 1, after);
                }
            }
        }
    }
}
