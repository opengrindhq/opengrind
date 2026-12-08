class Solution {
    public int maxDotProduct(int[] nums1, int[] nums2) {
        int n = nums1.length, m = nums2.length;
        long none = -(1L << 60);
        long[][] dp = new long[n + 1][m + 1];
        for (long[] row : dp) {
            Arrays.fill(row, none);
        }
        for (int i = 1; i <= n; i++) {
            for (int j = 1; j <= m; j++) {
                long pair = (long) nums1[i - 1] * nums2[j - 1] + Math.max(0L, dp[i - 1][j - 1]);
                dp[i][j] = Math.max(Math.max(dp[i - 1][j], dp[i][j - 1]), pair);
            }
        }
        return (int) dp[n][m];
    }
}
