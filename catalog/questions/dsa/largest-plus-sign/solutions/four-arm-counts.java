class Solution {
    public int orderOfLargestPlusSign(int n, int[][] mines) {
        int[][] grid = new int[n][n];
        for (int[] line : grid) {
            Arrays.fill(line, 1);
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
        for (int i = n - 1; i >= 0; i--) {
            for (int j = n - 1; j >= 0; j--) {
                if (grid[i][j] == 1) {
                    down[i][j] = (i < n - 1 ? down[i + 1][j] : 0) + 1;
                    right[i][j] = (j < n - 1 ? right[i][j + 1] : 0) + 1;
                }
            }
        }
        // A plus sign is as big as its shortest arm lets it be.
        int[][] order = new int[n][n];
        int best = 0;
        for (int row = 0; row < n; row++) {
            for (int col = 0; col < n; col++) {
                order[row][col] = Math.min(Math.min(up[row][col], down[row][col]), Math.min(left[row][col], right[row][col]));
                best = Math.max(best, order[row][col]);
            }
        }
        return best;
    }
}
