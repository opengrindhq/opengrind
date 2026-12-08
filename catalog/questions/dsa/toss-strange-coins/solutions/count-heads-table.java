class Solution {
    public double headsProbability(double[] prob, int target) {
        int n = prob.length;
        double[] dp = new double[n + 1];
        dp[0] = 1.0;
        for (double p : prob) {
            // High to low, so dp[j - 1] still holds the count from before this coin.
            for (int j = n; j >= 1; j--) {
                dp[j] = dp[j] * (1 - p) + dp[j - 1] * p;
            }
            dp[0] *= 1 - p;
        }
        return dp[target];
    }
}
