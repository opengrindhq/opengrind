class Solution {
    public int longestLine(int[][] mat) {
        int m = mat.length, n = mat[0].length;
        // Each table holds, for every cell, the run of ones that ends at that cell in one direction.
        int[][] across = new int[m][n];
        int[][] down = new int[m][n];
        int[][] downRight = new int[m][n];
        int[][] downLeft = new int[m][n];
        int best = 0;
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++) {
                if (mat[i][j] != 1) continue;
                across[i][j] = (j > 0 ? across[i][j - 1] : 0) + 1;
                down[i][j] = (i > 0 ? down[i - 1][j] : 0) + 1;
                downRight[i][j] = (i > 0 && j > 0 ? downRight[i - 1][j - 1] : 0) + 1;
                downLeft[i][j] = (i > 0 && j + 1 < n ? downLeft[i - 1][j + 1] : 0) + 1;
                best = Math.max(best, Math.max(Math.max(across[i][j], down[i][j]),
                        Math.max(downRight[i][j], downLeft[i][j])));
            }
        return best;
    }
}
