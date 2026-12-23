class Solution {
    public int maxProfit(int[] prices, int fee) {
        int n = prices.length;
        // cash[i]: the best total after day i with no share. holding[i]: the best total after day i with one share.
        int[] cash = new int[n];
        int[] holding = new int[n];
        holding[0] = -prices[0];
        for (int i = 1; i < n; i++) {
            int price = prices[i];
            int wait = cash[i - 1];
            int keep = holding[i - 1];
            int sell = keep + price - fee; // the fee is paid here, once for each trade
            int buy = wait - price;
            cash[i] = Math.max(wait, sell);
            holding[i] = Math.max(keep, buy);
        }
        return cash[n - 1];
    }
}
