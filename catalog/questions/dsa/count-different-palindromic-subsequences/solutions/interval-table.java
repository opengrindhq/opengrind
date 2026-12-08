class Solution {
    public int countPalindromicSubsequences(String s) {
        final long MOD = 1000000007L;
        int n = s.length();
        int[] codes = new int[n];
        for (int i = 0; i < n; i++) codes[i] = s.charAt(i) - 'a';
        // first[k][i]: first position at or after i holding letter k (n if none).
        // last[k][j]: last position at or before j holding letter k (-1 if none).
        int[][] first = new int[4][n + 1];
        int[][] last = new int[4][n];
        for (int k = 0; k < 4; k++) {
            first[k][n] = n;
            for (int i = n - 1; i >= 0; i--) first[k][i] = codes[i] == k ? i : first[k][i + 1];
            for (int j = 0; j < n; j++) last[k][j] = codes[j] == k ? j : (j > 0 ? last[k][j - 1] : -1);
        }
        long[][] dp = new long[n + 1][n + 1];
        for (int i = n - 1; i >= 0; i--) {
            for (int j = i; j < n; j++) {
                long total = 0;
                for (int k = 0; k < 4; k++) {
                    int lo = first[k][i];
                    if (lo > j) continue;
                    total += 1;
                    int hi = last[k][j];
                    if (lo < hi) total += 1 + dp[lo + 1][hi - 1];
                }
                dp[i][j] = total % MOD;
            }
        }
        return (int) dp[0][n - 1];
    }
}
