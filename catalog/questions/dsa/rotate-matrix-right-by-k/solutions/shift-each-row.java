class Solution {
    public int[][] rotateMatrixRight(int[][] mat, int k) {
        int n = mat.length, m = mat[0].length;
        int s = k % m;
        int[][] out = new int[n][m];
        for (int j = 0; j < m; j++) {
            int target = j + s;
            int place = target % m;
            for (int i = 0; i < n; i++)
                out[i][place] = mat[i][j];
        }
        return out;
    }
}
