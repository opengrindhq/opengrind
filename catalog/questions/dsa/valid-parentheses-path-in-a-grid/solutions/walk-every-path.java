class Solution {
    public boolean hasValidPath(char[][] grid) {
        return walk(grid, 0, 0, change(grid[0][0]));
    }

    private int change(char bracket) {
        return bracket == '(' ? 1 : -1;
    }

    // balance: brackets opened minus brackets closed, this cell included.
    private boolean walk(char[][] grid, int i, int j, int balance) {
        int m = grid.length, n = grid[0].length;
        if (balance < 0) return false;
        if (i == m - 1 && j == n - 1) return balance == 0;
        if (i + 1 < m && walk(grid, i + 1, j, balance + change(grid[i + 1][j]))) return true;
        if (j + 1 < n && walk(grid, i, j + 1, balance + change(grid[i][j + 1]))) return true;
        return false;
    }
}
