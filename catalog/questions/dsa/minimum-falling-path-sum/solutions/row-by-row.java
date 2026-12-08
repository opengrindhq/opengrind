class Solution {
    public int minFallingPathSum(int[][] matrix) {
        int n = matrix.length;
        int[] best = matrix[0].clone();
        for (int i = 1; i < n; i++) {
            int[] next = new int[n];
            for (int j = 0; j < n; j++) {
                int cheapest = best[j];
                if (j > 0) {
                    cheapest = Math.min(cheapest, best[j - 1]);
                }
                if (j < n - 1) {
                    cheapest = Math.min(cheapest, best[j + 1]);
                }
                next[j] = matrix[i][j] + cheapest;
            }
            best = next;
        }
        int result = best[0];
        for (int v : best) {
            result = Math.min(result, v);
        }
        return result;
    }
}
