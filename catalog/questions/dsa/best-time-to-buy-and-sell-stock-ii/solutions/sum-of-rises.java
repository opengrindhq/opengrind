class Solution {
    public int maxProfit(int[] prices) {
        int total = 0;
        for (int day = 1; day < prices.length; day++) {
            int yesterday = prices[day - 1];
            int today = prices[day];
            int change = today - yesterday;
            if (change > 0) { // hold a share that night only when the price rises
                total += change;
            }
        }
        return total;
    }
}
