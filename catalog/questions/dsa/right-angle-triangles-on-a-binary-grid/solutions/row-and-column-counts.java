class Solution {
    public long countRightTriangles(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        long[] rowCount = new long[m];
        long[] colCount = new long[n];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                rowCount[r] += grid[r][c];
                colCount[c] += grid[r][c];
            }
        }
        long total = 0;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                // A one is a corner: its row partners and column partners pair up freely.
                if (grid[r][c] == 1) total += (rowCount[r] - 1) * (colCount[c] - 1);
            }
        }
        return total;
    }
}
