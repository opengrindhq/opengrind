class Solution {
    public int maxProfit(int[] prices) {
        int n = prices.length;
        // cheapest[i] is the lowest price on any of days 0..i.
        int[] cheapest = new int[n];
        cheapest[0] = prices[0];
        for (int i = 1; i < n; i++) {
            cheapest[i] = Math.min(cheapest[i - 1], prices[i]);
        }
        int best = 0;
        for (int sell = 1; sell < n; sell++) {
            int cost = cheapest[sell - 1]; // the cheapest day before the sale
            int profit = prices[sell] - cost;
            best = Math.max(best, profit);
        }
        return best;
    }
}
