class Solution {
    public int oddCells(int m, int n, int[][] indices) {
        int[][] grid = new int[m][n];
        for (int[] pick : indices) {
            int r = pick[0], c = pick[1];
            for (int j = 0; j < n; j++) grid[r][j]++;
            for (int i = 0; i < m; i++) grid[i][c]++;
        }
        int odd = 0;
        for (int[] row : grid)
            for (int value : row) odd += value % 2;
        return odd;
    }
}
