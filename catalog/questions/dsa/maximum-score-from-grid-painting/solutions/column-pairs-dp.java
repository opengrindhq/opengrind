class Solution {
    public long maximumScore(int[][] grid) {
        int n = grid.length;
        final long NEG = -(1L << 62);
        // best[b][a]: the best total so far, where column c is painted to height b and column c - 1 to height a.
        // Columns before c - 1 are already scored. Heights run from 0 (nothing painted) to n (all painted).
        long[][] best = new long[n + 1][n + 1];
        for (int b = 0; b <= n; b++) {
            Arrays.fill(best[b], NEG);
            best[b][0] = 0;
        }
        for (int c = 0; c < n; c++) {
            // prefix[r] is the sum of grid[0..r-1][c], the cells of column c above row r.
            long[] prefix = new long[n + 1];
            for (int r = 0; r < n; r++) prefix[r + 1] = prefix[r] + grid[r][c];
            long[][] nxt = new long[n + 1][n + 1];
            for (int b = 0; b <= n; b++) {
                long[] row = best[b];
                // gain[h]: what column c scores when its taller neighbour has height h, its white cells from row b to h - 1.
                long[] gain = new long[n + 1];
                for (int h = 0; h <= n; h++) gain[h] = Math.max(0, prefix[h] - prefix[b]);
                // shorter[d]: the best total before column c over left heights a <= d. The right height d decides the gain.
                long[] shorter = row.clone();
                for (int d = 1; d <= n; d++) shorter[d] = Math.max(shorter[d - 1], row[d]);
                // taller[d + 1]: the best total with column c, over left heights a > d. The left height decides the gain.
                long[] taller = new long[n + 2];
                taller[n + 1] = NEG;
                for (int a = n; a >= 0; a--) taller[a] = Math.max(taller[a + 1], row[a] + gain[a]);
                for (int d = 0; d <= n; d++) nxt[d][b] = Math.max(shorter[d] + gain[d], taller[d + 1]);
            }
            best = nxt;
        }
        // The empty column past the grid can't be painted, so only next height 0 counts.
        long answer = 0;
        for (long total : best[0]) answer = Math.max(answer, total);
        return answer;
    }
}
