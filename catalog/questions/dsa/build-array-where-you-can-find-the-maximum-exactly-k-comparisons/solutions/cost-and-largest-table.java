class Solution {
    public int numOfArrays(int n, int m, int k) {
        final long MOD = 1000000007L;
        // ways[c][v]: arrays built so far with c raises whose largest value is v.
        long[][] ways = new long[k + 1][m + 1];
        ways[0][0] = 1;
        for (int step = 0; step < n; step++) {
            long[][] nxt = new long[k + 1][m + 1];
            for (int c = 0; c <= k; c++) {
                long below = 0;
                for (int v = 1; v <= m; v++) {
                    if (c > 0) below = (below + ways[c - 1][v - 1]) % MOD;
                    nxt[c][v] = ((long) v * ways[c][v] + below) % MOD;
                }
            }
            ways = nxt;
        }
        long total = 0;
        for (int v = 1; v <= m; v++) total = (total + ways[k][v]) % MOD;
        return (int) total;
    }
}
