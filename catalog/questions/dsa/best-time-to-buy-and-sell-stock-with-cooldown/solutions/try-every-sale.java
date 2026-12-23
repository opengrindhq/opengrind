class Solution {
    public int maxProfit(int[] prices) {
        int n = prices.length;
        // best[k] is the most profit available from day k onward, when we own nothing.
        int[] best = new int[n + 2];
        for (int i = n - 1; i >= 0; i--) {
            int skip = best[i + 1];
            int trade = Integer.MIN_VALUE; // best total if we buy on day i
            for (int j = i + 1; j < n; j++) {
                // Buy on day i, sell on day j, then day j + 1 is cooldown and buying is allowed from day j + 2.
                int total = prices[j] - prices[i] + best[j + 2];
                trade = Math.max(trade, total);
            }
            best[i] = Math.max(skip, trade);
        }
        return best[0];
    }
}
