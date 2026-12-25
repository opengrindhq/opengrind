class Solution {
    public int maxDotProduct(int[] nums1, int[] nums2) {
        int n = nums1.length, m = nums2.length;
        long none = -(1L << 60); // an empty beginning holds no pair, so it has no score
        // dp[i][j]: the best score using the first i values of nums1 and the first j of nums2.
        long[][] dp = new long[n + 1][m + 1];
        for (long[] row : dp) {
            Arrays.fill(row, none);
        }
        for (int i = 1; i <= n; i++) {
            long x = nums1[i - 1];
            for (int j = 1; j <= m; j++) {
                long y = nums2[j - 1];
                long diag = dp[i - 1][j - 1], up = dp[i - 1][j], left = dp[i][j - 1];
                // Pair x with y. Add the best score before both, or nothing if that score is negative.
                long product = x * y;
                long before = Math.max(0L, diag);
                long pair = product + before;
                // Or leave out x (up), or leave out y (left).
                dp[i][j] = Math.max(Math.max(up, left), pair);
            }
        }
        return (int) dp[n][m];
    }
}
