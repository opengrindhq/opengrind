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
                if (grid[r][c] == 1) {
                    // Leave out the corner itself, then pair every row partner with every column partner.
                    long rowPartners = rowCount[r] - 1;
                    long colPartners = colCount[c] - 1;
                    long made = rowPartners * colPartners;
                    total += made;
                }
            }
        }
        return total;
    }
}
