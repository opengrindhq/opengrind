class Solution {
    public int minDistance(String word1, String word2) {
        int n = word1.length(), m = word2.length();
        // dp[i][j]: the fewest changes that turn the first i letters of word1 into the first j of word2.
        int[][] dp = new int[n + 1][m + 1];
        for (int i = 0; i <= n; i++) dp[i][0] = i;
        for (int j = 0; j <= m; j++) dp[0][j] = j;
        for (int i = 1; i <= n; i++) {
            char a = word1.charAt(i - 1);
            for (int j = 1; j <= m; j++) {
                char b = word2.charAt(j - 1);
                int above = dp[i - 1][j], left = dp[i][j - 1], corner = dp[i - 1][j - 1];
                if (a == b) {
                    dp[i][j] = corner;
                } else {
                    // One change: remove a (above), add b (left) or swap a for b (corner).
                    dp[i][j] = 1 + Math.min(above, Math.min(left, corner));
                }
            }
        }
        return dp[n][m];
    }
}
