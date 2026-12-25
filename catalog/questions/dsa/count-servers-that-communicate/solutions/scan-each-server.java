class Solution {
    // Look along row i, then down column j, for a server other than this one.
    private boolean hasCompany(int[][] grid, int i, int j) {
        for (int c = 0; c < grid[0].length; c++)
            if (c != j && grid[i][c] == 1) return true;
        for (int r = 0; r < grid.length; r++)
            if (r != i && grid[r][j] == 1) return true;
        return false;
    }

    public int countServers(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        int total = 0;
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                if (grid[i][j] == 1 && hasCompany(grid, i, j)) total++;
        return total;
    }
}
