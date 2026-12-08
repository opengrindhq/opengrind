class Solution {
    public int maxCollectedFruits(int[][] fruits) {
        int n = fruits.length;
        long total = 0;
        for (int i = 0; i < n; i++) {
            total += fruits[i][i];
        }
        total += bestAboveDiagonal(fruits);
        int[][] transposed = new int[n][n];
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                transposed[j][i] = fruits[i][j];
            }
        }
        total += bestAboveDiagonal(transposed);
        return (int) total;
    }

    private static long bestAboveDiagonal(int[][] grid) {
        int n = grid.length;
        long unreachable = -1;
        long[] best = new long[n];
        java.util.Arrays.fill(best, unreachable);
        best[n - 1] = grid[0][n - 1];
        for (int row = 1; row < n - 1; row++) {
            long[] current = new long[n];
            java.util.Arrays.fill(current, unreachable);
            for (int col = row + 1; col < n; col++) {
                long reach = best[col - 1];
                reach = Math.max(reach, best[col]);
                if (col + 1 < n) {
                    reach = Math.max(reach, best[col + 1]);
                }
                if (reach >= 0) {
                    current[col] = reach + grid[row][col];
                }
            }
            best = current;
        }
        return best[n - 1];
    }
}
