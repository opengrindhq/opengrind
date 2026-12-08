class Solution {
    public int countWinningSequences(String s) {
        final long MOD = 1_000_000_007L;
        int n = s.length(), width = 2 * n + 1, mid = n;
        long[][] dp = new long[3][width];
        for (int b = 0; b < 3; b++) dp[b][mid + gain(b, code(s.charAt(0)))] = 1;
        for (int i = 1; i < n; i++) {
            int a = code(s.charAt(i));
            long[] total = new long[width];
            for (int j = 0; j < width; j++) total[j] = (dp[0][j] + dp[1][j] + dp[2][j]) % MOD;
            long[][] nxt = new long[3][width];
            for (int b = 0; b < 3; b++) {
                int g = gain(b, a);
                for (int j = 0; j < width; j++) {
                    int t = j + g;
                    if (t >= 0 && t < width) nxt[b][t] = (total[j] - dp[b][j] + MOD) % MOD;
                }
            }
            dp = nxt;
        }
        long ans = 0;
        for (int b = 0; b < 3; b++)
            for (int j = mid + 1; j < width; j++) ans = (ans + dp[b][j]) % MOD;
        return (int) ans;
    }

    private static int code(char c) {
        return c == 'F' ? 0 : (c == 'W' ? 1 : 2);
    }

    private static int gain(int b, int a) {
        int d = ((b - a) % 3 + 3) % 3;
        return d == 1 ? 1 : (d == 2 ? -1 : 0);
    }
}
