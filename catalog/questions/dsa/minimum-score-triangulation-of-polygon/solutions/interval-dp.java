class Solution {
    public int minScoreTriangulation(int[] values) {
        int n = values.length;
        int[][] best = new int[n][n];
        for (int length = 2; length < n; length++) {
            for (int i = 0; i + length < n; i++) {
                int j = i + length;
                int cheapest = Integer.MAX_VALUE;
                for (int k = i + 1; k < j; k++) {
                    cheapest = Math.min(cheapest, best[i][k] + best[k][j] + values[i] * values[k] * values[j]);
                }
                best[i][j] = cheapest;
            }
        }
        return best[0][n - 1];
    }
}
