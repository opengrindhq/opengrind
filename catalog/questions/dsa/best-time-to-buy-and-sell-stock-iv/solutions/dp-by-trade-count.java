class Solution {
    public int maxProfit(int k, int[] prices) {
        final int neg = Integer.MIN_VALUE / 2;
        // buy[j]: best total while holding one share, after at most j buys.
        // sell[j]: best total while holding nothing, after at most j finished trades.
        int[] buy = new int[k + 1];
        int[] sell = new int[k + 1];
        java.util.Arrays.fill(buy, neg);
        for (int day = 0; day < prices.length; day++) {
            int price = prices[day];
            int[] previousSell = sell.clone();
            for (int j = 1; j <= k; j++) {
                int earned = previousSell[j - 1]; // what the trades before this one made
                int keep = buy[j];
                int bought = earned - price;
                buy[j] = Math.max(keep, bought);
                int wait = sell[j];
                int sold = buy[j] + price;
                sell[j] = Math.max(wait, sold);
            }
        }
        return sell[k];
    }
}
