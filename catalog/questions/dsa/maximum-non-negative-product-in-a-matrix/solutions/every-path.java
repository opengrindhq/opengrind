class Solution {
    private int m, n;
    private long best;

    public int maxProductPath(int[][] grid) {
        m = grid.length;
        n = grid[0].length;
        best = Long.MIN_VALUE;
        walk(grid, 0, 0, grid[0][0]);
        if (best < 0) return -1;
        return (int) (best % 1_000_000_007L);
    }

    private void walk(int[][] grid, int r, int c, long product) {
        // product: the numbers on this path so far, multiplied together, this cell counted.
        boolean finish = r == m - 1 && c == n - 1;
        if (finish) {
            best = Math.max(best, product);
            return;
        }
        if (r + 1 < m) walk(grid, r + 1, c, product * grid[r + 1][c]);
        if (c + 1 < n) walk(grid, r, c + 1, product * grid[r][c + 1]);
    }
}
