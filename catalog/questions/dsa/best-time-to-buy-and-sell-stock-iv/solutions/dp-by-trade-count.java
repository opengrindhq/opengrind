class Solution {
    public int maxProfit(int k, int[] prices) {
        final int neg = Integer.MIN_VALUE / 2;
        // sell[j]: best profit after at most j completed trades, holding nothing.
        // buy[j]: best cash after at most j buys, holding one share.
        int[] buy = new int[k + 1];
        int[] sell = new int[k + 1];
        java.util.Arrays.fill(buy, neg);
        for (int price : prices) {
            int[] previousSell = sell.clone();
            for (int j = 1; j <= k; j++) {
                buy[j] = Math.max(buy[j], previousSell[j - 1] - price);
                sell[j] = Math.max(sell[j], buy[j] + price);
            }
        }
        return sell[k];
    }
}
