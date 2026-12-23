class Solution {
    public int cherryPickup(int[][] grid) {
        int answer = walk(grid, 0, 0, grid[0].length - 1);
        return answer;
    }

    // The most cherries from this row down, with the robots in columns a and b.
    private int walk(int[][] grid, int row, int a, int b) {
        int rows = grid.length, cols = grid[0].length;
        int here = (a == b) ? grid[row][a] : grid[row][a] + grid[row][b];
        if (row == rows - 1) return here;
        int below = 0;
        for (int x = Math.max(0, a - 1); x <= Math.min(cols - 1, a + 1); x++)
            for (int y = Math.max(0, b - 1); y <= Math.min(cols - 1, b + 1); y++)
                below = Math.max(below, walk(grid, row + 1, x, y));
        int total = here + below;
        return total;
    }
}
