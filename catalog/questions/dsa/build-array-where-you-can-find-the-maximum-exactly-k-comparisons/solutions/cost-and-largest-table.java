class Solution {
    public int numOfArrays(int n, int m, int k) {
        final long MOD = 1000000007L;
        // ways[c][v]: arrays built so far with c raises whose largest value is v.
        long[][] ways = new long[k + 1][m + 1];
        ways[0][0] = 1; // the empty array: the running best is 0
        for (int length = 1; length <= n; length++) {
            long[][] before = ways;
            ways = new long[k + 1][m + 1];
            for (int c = 0; c <= k; c++) {
                long[] keep = new long[m + 1]; // the new value is at most v, and v was already the best
                long[] rise = new long[m + 1]; // the new value is v, and it beats a smaller best
                for (int v = 1; v <= m; v++) {
                    keep[v] = v * before[c][v] % MOD;
                    if (c > 0) rise[v] = (rise[v - 1] + before[c - 1][v - 1]) % MOD;
                    ways[c][v] = (keep[v] + rise[v]) % MOD;
                }
            }
        }
        long total = 0;
        for (int v = 1; v <= m; v++) total = (total + ways[k][v]) % MOD;
        return (int) total;
    }
}
