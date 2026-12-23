class Solution {
    public int longestPalindromeSubseq(String s) {
        int n = s.length();
        // dp[i][j]: the longest palindrome in the piece from s[i] to s[j]. An empty piece, j before i, stays 0.
        int[][] dp = new int[n][n];
        for (int i = n - 1; i >= 0; i--) {
            char first = s.charAt(i);
            dp[i][i] = 1;
            for (int j = i + 1; j < n; j++) {
                char last = s.charAt(j);
                int inside = dp[i + 1][j - 1], below = dp[i + 1][j], left = dp[i][j - 1];
                if (first == last) {
                    // Keep both ends around the best of the piece inside them.
                    dp[i][j] = inside + 2;
                } else {
                    // Both ends can't stay: drop the first (below) or the last (left).
                    dp[i][j] = Math.max(below, left);
                }
            }
        }
        return dp[0][n - 1];
    }
}
