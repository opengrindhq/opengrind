class Solution {
    public int minSwitchingPathSum(int[][] grid1, int[][] grid2, int switch_cost) {
        long INF = 1L << 62;
        int rows = grid1.length, cols = grid1[0].length;
        long[] prev0 = new long[cols], prev1 = new long[cols];
        long[] cur0 = new long[cols], cur1 = new long[cols];
        java.util.Arrays.fill(prev0, INF);
        java.util.Arrays.fill(prev1, INF);
        for (int r = 0; r < rows; r++) {
            java.util.Arrays.fill(cur0, INF);
            java.util.Arrays.fill(cur1, INF);
            for (int c = 0; c < cols; c++) {
                long h0, h1;
                if (r == 0 && c == 0) {
                    h0 = grid1[0][0];
                    h1 = INF;
                } else {
                    long up0 = r > 0 ? prev0[c] : INF;
                    long up1 = r > 0 ? prev1[c] : INF;
                    long left0 = c > 0 ? cur0[c - 1] : INF;
                    long left1 = c > 0 ? cur1[c - 1] : INF;
                    h0 = Math.min(up0, left0) + grid1[r][c];
                    h1 = Math.min(up1, left1) + grid2[r][c];
                }
                cur0[c] = Math.min(h0, h1 + switch_cost);
                cur1[c] = Math.min(h1, h0 + switch_cost);
            }
            long[] t0 = prev0; prev0 = cur0; cur0 = t0;
            long[] t1 = prev1; prev1 = cur1; cur1 = t1;
        }
        return (int) Math.min(prev0[cols - 1], prev1[cols - 1]);
    }
}
