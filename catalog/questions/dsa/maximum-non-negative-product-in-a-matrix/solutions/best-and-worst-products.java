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
                long[] above = r > 0 ? new long[] {best[r - 1][c], worst[r - 1][c]} : new long[0];
                long[] left = c > 0 ? new long[] {best[r][c - 1], worst[r][c - 1]} : new long[0];
                long[] fromAbove = times(above, v);
                long[] fromLeft = times(left, v);
                best[r][c] = Long.MIN_VALUE;
                worst[r][c] = Long.MAX_VALUE;
                for (long[] products : new long[][] {fromAbove, fromLeft}) {
                    for (long product : products) {
                        best[r][c] = Math.max(best[r][c], product);
                        worst[r][c] = Math.min(worst[r][c], product);
                    }
                }
            }
        }
        long result = best[m - 1][n - 1];
        if (result < 0) return -1;
        return (int) (result % MOD);
    }

    private long[] times(long[] numbers, long v) {
        long[] products = new long[numbers.length];
        for (int i = 0; i < numbers.length; i++) products[i] = numbers[i] * v;
        return products;
    }
}
