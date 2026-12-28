class Solution {
    public int[] getBiggestThree(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        // Padded by one row and one column on each side, so every lookup stays inside the arrays.
        int[][] downRight = new int[m + 2][n + 2];
        int[][] downLeft = new int[m + 2][n + 2];
        for (int i = 1; i <= m; i++) {
            for (int j = 1; j <= n; j++) {
                int value = grid[i - 1][j - 1];
                int aboveLeft = downRight[i - 1][j - 1];
                int aboveRight = downLeft[i - 1][j + 1];
                downRight[i][j] = value + aboveLeft;
                downLeft[i][j] = value + aboveRight;
            }
        }
        TreeSet<Integer> sums = new TreeSet<>();
        // From here rows and columns count from 1, as in the padded arrays.
        for (int r = 1; r <= m; r++) {
            for (int c = 1; c <= n; c++) {
                sums.add(grid[r - 1][c - 1]);
                for (int k = 1; r - k >= 1 && r + k <= m && c - k >= 1 && c + k <= n; k++) {
                    int top = r - k, bottom = r + k, left = c - k, right = c + k;
                    // Each side is named after the one corner it counts, so no corner is counted twice.
                    int topSide = downRight[r - 1][right - 1] - downRight[top - 1][c - 1];
                    int rightSide = downLeft[bottom - 1][c + 1] - downLeft[r - 1][right + 1];
                    int bottomSide = downRight[bottom][c] - downRight[r][left];
                    int leftSide = downLeft[r][left] - downLeft[top][c];
                    int total = topSide + rightSide + bottomSide + leftSide;
                    sums.add(total);
                }
            }
        }
        return firstThree(sums);
    }

    private int[] firstThree(TreeSet<Integer> sums) {
        int[] best = new int[Math.min(3, sums.size())];
        int i = 0;
        for (int value : sums.descendingSet()) {
            if (i == best.length) break;
            best[i++] = value;
        }
        return best;
    }
}
