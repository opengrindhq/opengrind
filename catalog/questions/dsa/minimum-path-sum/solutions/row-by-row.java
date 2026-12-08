class Solution {
    public int minPathSum(int[][] grid) {
        int rows = grid.length;
        int cols = grid[0].length;
        int[] best = new int[cols];
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (r == 0 && c == 0) {
                    best[c] = grid[0][0];
                } else if (r == 0) {
                    best[c] = best[c - 1] + grid[r][c];
                } else if (c == 0) {
                    best[c] = best[c] + grid[r][c];
                } else {
                    best[c] = Math.min(best[c], best[c - 1]) + grid[r][c];
                }
            }
        }
        return best[cols - 1];
    }
}
