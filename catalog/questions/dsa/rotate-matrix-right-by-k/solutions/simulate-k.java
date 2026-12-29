class Solution {
    public int[][] rotateMatrixRight(int[][] mat, int k) {
        int n = mat.length, m = mat[0].length;
        int[][] rows = mat;
        for (int rotation = 1; rotation <= k; rotation++) {
            int[][] moved = new int[n][m];
            for (int i = 0; i < n; i++) {
                moved[i][0] = rows[i][m - 1];
                for (int j = 1; j < m; j++)
                    moved[i][j] = rows[i][j - 1];
            }
            rows = moved;
        }
        return rows;
    }
}
