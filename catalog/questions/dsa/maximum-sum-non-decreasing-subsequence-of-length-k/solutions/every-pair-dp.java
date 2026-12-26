class Solution {
    public int maxSumOfLengthK(int[] nums, int k) {
        int n = nums.length;
        final int NONE = Integer.MIN_VALUE;
        // dp[i][l] is the best sum of a non-decreasing run of length l that ends at index i.
        int[][] dp = new int[n][k + 1];
        int best = NONE;
        for (int i = 0; i < n; i++) {
            Arrays.fill(dp[i], NONE);
            dp[i][1] = nums[i];
            for (int j = 0; j < i; j++) {
                if (nums[j] <= nums[i]) {
                    for (int l = 2; l <= k; l++) {
                        if (dp[j][l - 1] != NONE) {
                            int cand = dp[j][l - 1] + nums[i];
                            dp[i][l] = Math.max(dp[i][l], cand);
                        }
                    }
                }
            }
            best = Math.max(best, dp[i][k]);
        }
        return best == NONE ? -1 : best;
    }
}
