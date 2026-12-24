class Solution {
    public int[][] multiply(int[][] mat1, int[][] mat2) {
        int m = mat1.length, k = mat2.length, n = mat2[0].length;
        int[][] res = new int[m][n];
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                int total = 0;
                for (int x = 0; x < k; x++) {
                    total += mat1[i][x] * mat2[x][j];
                }
                res[i][j] = total;
            }
        }
        return res;
    }
}
