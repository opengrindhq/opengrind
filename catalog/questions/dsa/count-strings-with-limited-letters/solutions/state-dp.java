class Solution {
    public int countStrings(int n) {
        final long MOD = 1000000007L;
        long[][] dp = new long[2][3];
        dp[0][0] = 1;
        for (int step = 0; step < n; step++) {
            long[][] nxt = new long[2][3];
            for (int b = 0; b < 2; b++) {
                for (int c = 0; c < 3; c++) {
                    long v = dp[b][c];
                    if (v == 0) continue;
                    nxt[b][c] = (nxt[b][c] + v) % MOD;
                    if (b < 1) nxt[b + 1][c] = (nxt[b + 1][c] + v) % MOD;
                    if (c < 2) nxt[b][c + 1] = (nxt[b][c + 1] + v) % MOD;
                }
            }
            dp = nxt;
        }
        long total = 0;
        for (int b = 0; b < 2; b++)
            for (int c = 0; c < 3; c++) total = (total + dp[b][c]) % MOD;
        return (int) total;
    }
}
