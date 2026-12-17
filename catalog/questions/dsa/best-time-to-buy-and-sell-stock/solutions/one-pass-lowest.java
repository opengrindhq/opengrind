class Solution {
    public int maxProfit(int[] prices) {
        int lowest = prices[0];
        int best = 0;
        for (int price : prices) {
            lowest = Math.min(lowest, price);
            int profit = price - lowest; // the best trade that sells today
            best = Math.max(best, profit);
        }
        return best;
    }
}
