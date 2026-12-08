class Solution {
    public int maxDifference(int[][] mat) {
        int n = mat.length;
        int NEG = -1000000000;
        int[][] best = new int[n + 1][n + 1];
        for (int[] row : best) Arrays.fill(row, NEG);
        for (int i = n - 1; i >= 0; i--) {
            for (int j = n - 1; j >= 0; j--) {
                best[i][j] = Math.max(mat[i][j], Math.max(best[i + 1][j], best[i][j + 1]));
            }
        }
        int ans = NEG;
        for (int c = 0; c < n - 1; c++) {
            for (int d = 0; d < n - 1; d++) {
                ans = Math.max(ans, best[c + 1][d + 1] - mat[c][d]);
            }
        }
        return ans;
    }
}
