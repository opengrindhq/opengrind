class Solution {
    public boolean canReach(int[][] grid, int x, int y) {
        return search(grid, x, y, 0, 0);
    }

    // Can the robot get from this cell to the target?
    private boolean search(int[][] grid, int x, int y, int r, int c) {
        int n = grid.length;
        if (r == n || c == n || grid[r][c] == 0) return false; // off the grid, or an obstacle
        if (r == x && c == y) return true; // the target itself
        if (search(grid, x, y, r + 1, c)) return true; // down
        return search(grid, x, y, r, c + 1); // right
    }
}
