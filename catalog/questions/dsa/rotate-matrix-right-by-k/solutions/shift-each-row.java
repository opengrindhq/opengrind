class Solution {
    public int[][] rotateMatrixRight(int[][] mat, int k) {
        int n = mat.length, m = mat[0].length;
        int s = k % m;
        int[][] out = new int[n][m];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
                out[i][j] = mat[i][(j - s + m) % m];
        return out;
    }
}
