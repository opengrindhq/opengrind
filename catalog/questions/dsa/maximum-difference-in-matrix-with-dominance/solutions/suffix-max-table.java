class Solution {
    public int maxDifference(int[][] mat) {
        int n = mat.length;
        int NEG = -1000000000;
        // best[i][j] is the largest value in rows at or below i and columns at or right of j.
        int[][] best = new int[n + 1][n + 1];
        for (int[] row : best) Arrays.fill(row, NEG);
        for (int i = n - 1; i >= 0; i--) {
            for (int j = n - 1; j >= 0; j--) {
                int below = best[i + 1][j];
                int right = best[i][j + 1];
                best[i][j] = Math.max(mat[i][j], Math.max(below, right));
            }
        }
        int ans = NEG;
        for (int c = 0; c < n - 1; c++) {
            for (int d = 0; d < n - 1; d++) {
                int partner = best[c + 1][d + 1];
                int diff = partner - mat[c][d];
                ans = Math.max(ans, diff);
            }
        }
        return ans;
    }
}
