class Solution {
    public int maxProductPath(int[][] grid) {
        final long MOD = 1_000_000_007L;
        int m = grid.length, n = grid[0].length;
        // best and worst: the largest and the smallest product of any path that reaches each cell.
        long[][] best = new long[m][n];
        long[][] worst = new long[m][n];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                long v = grid[r][c];
                if (r == 0 && c == 0) {
                    best[r][c] = v;
                    worst[r][c] = v;
                    continue;
                }
                // A negative number swaps the order, so the largest product can come from the smallest one before it.
                long hi = Long.MIN_VALUE, lo = Long.MAX_VALUE;
                if (r > 0) {
                    for (long x : new long[] {best[r - 1][c], worst[r - 1][c]}) {
                        hi = Math.max(hi, v * x);
                        lo = Math.min(lo, v * x);
                    }
                }
                if (c > 0) {
                    for (long x : new long[] {best[r][c - 1], worst[r][c - 1]}) {
                        hi = Math.max(hi, v * x);
                        lo = Math.min(lo, v * x);
                    }
                }
                best[r][c] = hi;
                worst[r][c] = lo;
            }
        }
        long result = best[m - 1][n - 1];
        if (result < 0) return -1;
        return (int) (result % MOD);
    }
}
