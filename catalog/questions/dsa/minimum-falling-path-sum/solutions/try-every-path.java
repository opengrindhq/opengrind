class Solution {
    // The smallest sum of a path from this cell to the bottom row.
    private int cheapestFrom(int[][] matrix, int row, int col) {
        int n = matrix.length;
        int value = matrix[row][col];
        if (row == n - 1) {
            return value;
        }
        int cheapest = Integer.MAX_VALUE;
        for (int nextCol = Math.max(col - 1, 0); nextCol <= Math.min(col + 1, n - 1); nextCol++) {
            int below = cheapestFrom(matrix, row + 1, nextCol);
            cheapest = Math.min(cheapest, below);
        }
        return value + cheapest;
    }

    public int minFallingPathSum(int[][] matrix) {
        int n = matrix.length;
        int best = Integer.MAX_VALUE;
        for (int top = 0; top < n; top++) {
            int total = cheapestFrom(matrix, 0, top);
            best = Math.min(best, total);
        }
        return best;
    }
}
