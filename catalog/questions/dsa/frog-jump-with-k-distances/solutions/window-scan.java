class Solution {
    public int minFrogCost(int[] heights, int k) {
        int n = heights.length;
        int[] dp = new int[n];
        for (int i = 1; i < n; i++) {
            int best = Integer.MAX_VALUE;
            for (int j = Math.max(0, i - k); j < i; j++) {
                best = Math.min(best, dp[j] + Math.abs(heights[i] - heights[j]));
            }
            dp[i] = best;
        }
        return dp[n - 1];
    }
}
