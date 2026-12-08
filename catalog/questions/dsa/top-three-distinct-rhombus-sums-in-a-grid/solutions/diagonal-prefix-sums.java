class Solution {
    public int[] getBiggestThree(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        // Padded by one row and one column on each side, so every lookup stays inside the arrays.
        int[][] downRight = new int[m + 2][n + 2];
        int[][] downLeft = new int[m + 2][n + 2];
        for (int i = 1; i <= m; i++) {
            for (int j = 1; j <= n; j++) {
                downRight[i][j] = grid[i - 1][j - 1] + downRight[i - 1][j - 1];
                downLeft[i][j] = grid[i - 1][j - 1] + downLeft[i - 1][j + 1];
            }
        }
        TreeSet<Integer> sums = new TreeSet<>();
        for (int r = 1; r <= m; r++) {
            for (int c = 1; c <= n; c++) {
                sums.add(grid[r - 1][c - 1]);
                for (int k = 1; r - k >= 1 && r + k <= m && c - k >= 1 && c + k <= n; k++) {
                    int total = downRight[r - 1][c + k - 1] - downRight[r - k - 1][c - 1]
                        + downLeft[r + k - 1][c + 1] - downLeft[r - 1][c + k + 1]
                        + downRight[r + k][c] - downRight[r][c - k]
                        + downLeft[r][c - k] - downLeft[r - k][c];
                    sums.add(total);
                }
            }
        }
        int[] top = new int[Math.min(3, sums.size())];
        int i = 0;
        for (int value : sums.descendingSet()) {
            if (i == top.length) break;
            top[i++] = value;
        }
        return top;
    }
}
