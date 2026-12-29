class Solution {
    private static final int unreached = 1000000000; // no path from this cell gets to the end

    // The cheapest cost of a path from this cell to the bottom-right corner.
    private int go(int[][] grid, int r, int c) {
        int n = grid.length, m = grid[0].length;
        int here = grid[r][c];
        if (c == m - 1) return r == n - 1 ? here : unreached;
        int ahead = unreached;
        for (int nr = r - 1; nr <= r + 1; nr++) {
            if (nr >= 0 && nr < n) ahead = Math.min(ahead, go(grid, nr, c + 1));
        }
        return ahead < unreached ? here + ahead : unreached;
    }

    public int minPathCost(int[][] grid) {
        return go(grid, grid.length - 1, 0);
    }
}
