class Solution {
    public int countPalindromicSubsequences(String s) {
        final long MOD = 1000000007L;
        int n = s.length();
        // first[k][i]: first position at or after i holding letter k (n if none).
        // last[k][j]: last position at or before j holding letter k (-1 if none).
        int[][] first = new int[4][n + 1];
        int[][] last = new int[4][n];
        for (int k = 0; k < 4; k++) {
            char ch = (char) ('a' + k);
            first[k][n] = n;
            for (int i = n - 1; i >= 0; i--) first[k][i] = s.charAt(i) == ch ? i : first[k][i + 1];
            for (int j = 0; j < n; j++) last[k][j] = s.charAt(j) == ch ? j : (j > 0 ? last[k][j - 1] : -1);
        }
        long[][] dp = new long[n + 1][n + 1];
        for (int i = n - 1; i >= 0; i--) {
            for (int j = i; j < n; j++) {
                // Three kinds of palindrome: one letter alone, an equal pair, and a pair wrapped around a shorter one.
                long alone = 0, pairs = 0, wrapped = 0;
                for (int k = 0; k < 4; k++) {
                    int lo = first[k][i];
                    if (lo <= j) {
                        alone += 1;
                        // Only the first and last of this letter: a pair inside them makes nothing new.
                        int hi = last[k][j];
                        if (lo < hi) {
                            pairs += 1;
                            wrapped += dp[lo + 1][hi - 1];
                        }
                    }
                }
                dp[i][j] = (alone + pairs + wrapped) % MOD;
            }
        }
        return (int) dp[0][n - 1];
    }
}
