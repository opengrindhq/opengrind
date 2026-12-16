class Solution {
    public int maxProfit(int[] prices) {
        int best = 0;
        int run = 0;
        for (int day = 1; day < prices.length; day++) {
            int change = prices[day] - prices[day - 1];
            run = Math.max(0, run + change); // below zero, buying today beats carrying on
            best = Math.max(best, run);
        }
        return best;
    }
}
