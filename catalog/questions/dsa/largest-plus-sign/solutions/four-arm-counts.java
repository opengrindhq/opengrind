class Solution {
    public int orderOfLargestPlusSign(int n, int[][] mines) {
        int[][] grid = new int[n][n];
        for (int[] row : grid) {
            Arrays.fill(row, 1);
        }
        for (int[] mine : mines) {
            grid[mine[0]][mine[1]] = 0;
        }
        // Consecutive ones ending at each cell in each direction, the cell itself included.
        int[][] up = new int[n][n], left = new int[n][n];
        int[][] down = new int[n][n], right = new int[n][n];
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 1) {
                    up[r][c] = (r > 0 ? up[r - 1][c] : 0) + 1;
                    left[r][c] = (c > 0 ? left[r][c - 1] : 0) + 1;
                }
            }
        }
        for (int r = n - 1; r >= 0; r--) {
            for (int c = n - 1; c >= 0; c--) {
                if (grid[r][c] == 1) {
                    down[r][c] = (r < n - 1 ? down[r + 1][c] : 0) + 1;
                    right[r][c] = (c < n - 1 ? right[r][c + 1] : 0) + 1;
                }
            }
        }
        int best = 0;
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                best = Math.max(best, Math.min(Math.min(up[r][c], down[r][c]), Math.min(left[r][c], right[r][c])));
            }
        }
        return best;
    }
}
