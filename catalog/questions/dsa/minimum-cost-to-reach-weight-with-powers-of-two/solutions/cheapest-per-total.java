class Solution {
    public int minCostToReach(int[] costs, int minWeight) {
        int[] dp = new int[minWeight + 1];
        for (int total = 1; total <= minWeight; total++) {
            int best = Integer.MAX_VALUE;
            for (int i = 0; i < costs.length; i++) {
                int prev = Math.max(0, total - (1 << i));
                best = Math.min(best, costs[i] + dp[prev]);
            }
            dp[total] = best;
        }
        return dp[minWeight];
    }
}
