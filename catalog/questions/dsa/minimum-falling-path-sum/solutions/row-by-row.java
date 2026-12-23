class Solution {
    public int minFallingPathSum(int[][] matrix) {
        int n = matrix.length;
        int[] best = matrix[0].clone(); // a path that ends in the top row is just that cell
        for (int i = 1; i < n; i++) {
            int[] above = best; // the smallest sums for the row above
            best = new int[n];
            for (int j = 0; j < n; j++) {
                // The cells above that can step to column j, kept inside the grid.
                int lo = Math.max(j - 1, 0), hi = Math.min(j + 1, n - 1);
                int cheapest = above[lo];
                for (int k = lo + 1; k <= hi; k++) {
                    cheapest = Math.min(cheapest, above[k]);
                }
                best[j] = matrix[i][j] + cheapest;
            }
        }
        int result = best[0];
        for (int sum : best) {
            result = Math.min(result, sum);
        }
        return result;
    }
}
