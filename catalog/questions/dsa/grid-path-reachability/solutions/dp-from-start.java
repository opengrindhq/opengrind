class Solution {
    public boolean canReach(int[][] grid, int x, int y) {
        int n = grid.length;
        boolean[][] reach = new boolean[n][n];
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 0) continue; // an obstacle: the robot can never stand here
                if (r == 0 && c == 0) {
                    reach[r][c] = true; // the start: the robot is already here
                    continue;
                }
                boolean above = r > 0 && reach[r - 1][c]; // can it arrive with a move down?
                boolean left = c > 0 && reach[r][c - 1]; // can it arrive with a move right?
                reach[r][c] = above || left;
            }
        }
        return reach[x][y];
    }
}
