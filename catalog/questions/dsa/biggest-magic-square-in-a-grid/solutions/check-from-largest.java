class Solution {
    public int largestMagicSquare(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        // rowSum[r][c]: total of row r before column c. colSum[r][c]: total of column c before row r.
        int[][] rowSum = new int[m][n + 1];
        int[][] colSum = new int[m + 1][n];
        // downRight[r][c]: total of the diagonal that runs down and right and ends at cell (r - 1, c - 1).
        // downLeft[r][c]: total of the diagonal that runs down and left and ends at cell (r - 1, c).
        int[][] downRight = new int[m + 1][n + 1];
        int[][] downLeft = new int[m + 1][n + 1];
        for (int r = 0; r < m; r++) {
            int below = r + 1;
            for (int c = 0; c < n; c++) {
                rowSum[r][c + 1] = rowSum[r][c] + grid[r][c];
                colSum[below][c] = colSum[r][c] + grid[r][c];
                downRight[below][c + 1] = downRight[r][c] + grid[r][c];
                downLeft[below][c] = downLeft[r][c + 1] + grid[r][c];
            }
        }

        for (int side = Math.min(m, n); side >= 2; side--) {
            for (int top = 0; top + side <= m; top++) {
                for (int left = 0; left + side <= n; left++) {
                    int bottom = top + side, right = left + side;
                    int target = rowSum[top][right] - rowSum[top][left];
                    int mainTotal = downRight[bottom][right] - downRight[top][left];
                    int otherTotal = downLeft[bottom][left] - downLeft[top][right];
                    boolean ok = mainTotal == target && otherTotal == target;
                    for (int step = 0; ok && step < side; step++) {
                        int r = top + step, c = left + step;
                        int rowTotal = rowSum[r][right] - rowSum[r][left];
                        int colTotal = colSum[bottom][c] - colSum[top][c];
                        ok = rowTotal == target && colTotal == target;
                    }
                    if (ok) return side;
                }
            }
        }
        return 1;
    }
}
