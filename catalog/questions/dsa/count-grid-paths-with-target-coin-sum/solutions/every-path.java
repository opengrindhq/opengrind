class Solution {
    private static final int MOD = 1_000_000_007;

    public int countPaths(int[][] grid, int k) {
        return walk(grid, k, 0, 0, grid[0][0]);
    }

    // Paths from (i, j) to the end that finish on k. total already holds this cell's coins.
    private int walk(int[][] grid, int k, int i, int j, int total) {
        int n = grid.length, m = grid[0].length;
        if (total > k) return 0;  // coins are never negative, so the total can't come back down
        if (i == n - 1 && j == m - 1) return total == k ? 1 : 0;
        long ways = 0;
        if (j + 1 < m) ways += walk(grid, k, i, j + 1, total + grid[i][j + 1]);
        if (i + 1 < n) ways += walk(grid, k, i + 1, j, total + grid[i + 1][j]);
        return (int) (ways % MOD);
    }
}
