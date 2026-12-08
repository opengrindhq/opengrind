class Solution {
    public long maximumScore(int[][] grid) {
        int n = grid.length;
        // prefix[c][r] is the sum of grid[0..r-1][c], the cells of column c above row r.
        long[][] prefix = new long[n][n + 1];
        for (int c = 0; c < n; c++)
            for (int r = 0; r < n; r++) prefix[c][r + 1] = prefix[c][r] + grid[r][c];
        final long NEG = -(1L << 62);
        // best[b][a]: the best total so far, where column c is painted to height b and column c - 1 to height a.
        long[][] best = new long[n + 1][n + 1];
        for (long[] line : best) Arrays.fill(line, NEG);
        for (int b = 0; b <= n; b++) best[b][0] = 0;
        for (int c = 0; c < n; c++) {
            long[] pc = prefix[c];
            long[][] nxt = new long[n + 1][n + 1];
            for (long[] line : nxt) Arrays.fill(line, NEG);
            for (int b = 0; b <= n; b++) {
                long[] row = best[b];
                // Column c's white cells from row b up to max(a, d) score, with a the left height and d the right.
                long[] suffix = new long[n + 2];
                Arrays.fill(suffix, NEG);
                for (int a = n; a >= 0; a--) {
                    long v = row[a];
                    if (v > NEG) {
                        if (a > b) v += pc[a] - pc[b];
                        suffix[a] = Math.max(suffix[a + 1], v);
                    } else {
                        suffix[a] = suffix[a + 1];
                    }
                }
                long run = NEG;
                for (int d = 0; d <= n; d++) {
                    if (row[d] > run) run = row[d];
                    long value = NEG;
                    if (run > NEG) value = run + (d > b ? pc[d] - pc[b] : 0);
                    if (suffix[d + 1] > value) value = suffix[d + 1];
                    nxt[d][b] = value;
                }
            }
            best = nxt;
        }
        // After the last column the current height must be 0, the empty column past the grid.
        long answer = 0;
        for (int a = 0; a <= n; a++) answer = Math.max(answer, best[0][a]);
        return answer;
    }
}
