class Solution {
    public int checkRecord(int n) {
        final long MOD = 1000000007L;
        long[][] ways = {{1, 0, 0}, {0, 0, 0}};
        for (int day = 0; day < n; day++) {
            long[][] nxt = new long[2][3];
            for (int a = 0; a < 2; a++) {
                for (int l = 0; l < 3; l++) {
                    long v = ways[a][l];
                    nxt[a][0] = (nxt[a][0] + v) % MOD;
                    if (a == 0) nxt[1][0] = (nxt[1][0] + v) % MOD;
                    if (l < 2) nxt[a][l + 1] = (nxt[a][l + 1] + v) % MOD;
                }
            }
            ways = nxt;
        }
        long total = 0;
        for (long[] row : ways)
            for (long x : row)
                total = (total + x) % MOD;
        return (int) total;
    }
}
