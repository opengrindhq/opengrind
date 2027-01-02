class Solution {
    public int longestSubsequence(int[] nums, int k) {
        int n = nums.length;
        // dp[i][j]: the longest subsequence that ends at position i and uses at most j switches.
        int[][] dp = new int[n][k + 1];
        for (int[] row : dp) Arrays.fill(row, 1);
        int answer = 0;
        for (int i = 0; i < n; i++) {
            for (int p = 0; p < i; p++) {
                for (int j = 0; j <= k; j++) {
                    int length;
                    if (nums[p] == nums[i]) {
                        length = dp[p][j] + 1;
                    } else if (j > 0) {
                        length = dp[p][j - 1] + 1;
                    } else {
                        continue;
                    }
                    dp[i][j] = Math.max(dp[i][j], length);
                }
            }
            answer = Math.max(answer, dp[i][k]);
        }
        return answer;
    }
}
