class Solution {
    public int[][] matrixReshape(int[][] mat, int r, int c) {
        int m = mat.length, n = mat[0].length;
        if (m * n != r * c) {
            return mat;
        }
        int[][] result = new int[r][c];
        for (int index = 0; index < m * n; index++) {
            int i = index / n, j = index % n;
            int row = index / c, col = index % c;
            int value = mat[i][j];
            result[row][col] = value;
        }
        return result;
    }
}
