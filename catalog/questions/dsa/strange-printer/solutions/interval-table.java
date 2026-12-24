class Solution {
    public int strangePrinter(String s) {
        int n = s.length();
        // dp[i][j] is the fewest turns that leave s[i..j] on the strip.
        int[][] dp = new int[n][n];
        for (int i = n - 1; i >= 0; i--) {
            dp[i][i] = 1;
            for (int j = i + 1; j < n; j++) {
                int rest = dp[i][j - 1];
                int alone = rest + 1;  // print s[j] in its own turn
                int best = alone;
                for (int k = i; k < j; k++) {
                    if (s.charAt(k) == s.charAt(j)) {
                        // The turn that prints s[k] runs on to j. The letters between go on top of it.
                        int before = dp[i][k];
                        int between = (k + 1 <= j - 1) ? dp[k + 1][j - 1] : 0;
                        int shared = before + between;
                        best = Math.min(best, shared);
                    }
                }
                dp[i][j] = best;
            }
        }
        return dp[0][n - 1];
    }
}
