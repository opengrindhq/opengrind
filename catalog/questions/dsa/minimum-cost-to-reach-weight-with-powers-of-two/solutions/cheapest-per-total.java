class Solution {
    public int minCostToReach(int[] costs, int minWeight) {
        int n = costs.length;
        // dp[total] is the lowest cost to reach a weight of total or more.
        int[] dp = new int[minWeight + 1];
        int[] left = new int[n];
        int[] ways = new int[n];
        for (int total = 1; total <= minWeight; total++) {
            // Buy each item last. What it leaves to reach is never below zero.
            int best = Integer.MAX_VALUE;
            for (int i = 0; i < n; i++) {
                left[i] = Math.max(0, total - (1 << i));
                ways[i] = costs[i] + dp[left[i]];
                best = Math.min(best, ways[i]);
            }
            dp[total] = best;
        }
        return dp[minWeight];
    }
}
