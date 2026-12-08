class Solution {
    public int strangePrinter(String s) {
        int n = s.length();
        // dp[i][j] is the fewest turns that leave s[i..j] on the strip.
        int[][] dp = new int[n][n];
        for (int i = n - 1; i >= 0; i--) {
            dp[i][i] = 1;
            for (int j = i + 1; j < n; j++) {
                int best = dp[i][j - 1] + 1;  // print s[j] in its own turn
                for (int k = i; k < j; k++) {
                    if (s.charAt(k) == s.charAt(j)) {
                        // One turn covers s[k..j]; the stretch between them is printed separately.
                        int inner = (k + 1 <= j - 1) ? dp[k + 1][j - 1] : 0;
                        best = Math.min(best, dp[i][k] + inner);
                    }
                }
                dp[i][j] = best;
            }
        }
        return dp[0][n - 1];
    }
}
