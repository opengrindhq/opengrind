class Solution {
    public boolean areSimilar(int[][] mat, int k) {
        for (int i = 0; i < mat.length; i++) {
            int m = mat[i].length;
            int s = k % m;
            if (i % 2 == 1) {
                s = (m - s) % m;  // a right shift by s is a left shift by m - s
            }
            for (int j = 0; j < m; j++) {
                if (mat[i][(j + s) % m] != mat[i][j]) {
                    return false;
                }
            }
        }
        return true;
    }
}
