class Solution {
    public int minPathSum(int[][] grid) {
        int answer = walk(grid, 0, 0);
        return answer;
    }

    // The smallest total from this cell to the finish, counting both.
    private int walk(int[][] grid, int r, int c) {
        int rows = grid.length;
        int cols = grid[0].length;
        int value = grid[r][c];
        int total;
        if (r == rows - 1 && c == cols - 1) {
            total = value;  // the finish: nothing left to add
            return total;
        }
        int best = Integer.MAX_VALUE;
        String move;
        if (r + 1 < rows) {
            move = "down";
            int down = walk(grid, r + 1, c);
            best = down;
        }
        if (c + 1 < cols) {
            move = "right";
            int right = walk(grid, r, c + 1);
            best = Math.min(best, right);
        }
        total = value + best;
        return total;
    }
}
