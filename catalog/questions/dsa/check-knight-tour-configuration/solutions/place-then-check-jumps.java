class Solution {
    public boolean checkValidGrid(int[][] grid) {
        int n = grid.length;
        int[] row = new int[n * n];  // row[step] and col[step] are where that step happened
        int[] col = new int[n * n];
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                row[grid[r][c]] = r;
                col[grid[r][c]] = c;
            }
        }
        if (row[0] != 0 || col[0] != 0) return false;
        for (int step = 0; step + 1 < n * n; step++) {
            int dr = Math.abs(row[step] - row[step + 1]);
            int dc = Math.abs(col[step] - col[step + 1]);
            if (Math.min(dr, dc) != 1 || Math.max(dr, dc) != 2) return false;
        }
        return true;
    }
}
