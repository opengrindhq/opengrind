class Solution {
    public int[][] matrixBlockSum(int[][] mat, int k) {
        int m = mat.length, n = mat[0].length;
        int[][] table = new int[m + 1][n + 1];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                table[r + 1][c + 1] = mat[r][c] + table[r][c + 1] + table[r + 1][c] - table[r][c];
            }
        }
        int[][] answer = new int[m][n];
        for (int i = 0; i < m; i++) {
            int r1 = Math.max(0, i - k), r2 = Math.min(m - 1, i + k);
            for (int j = 0; j < n; j++) {
                int c1 = Math.max(0, j - k), c2 = Math.min(n - 1, j + k);
                answer[i][j] = table[r2 + 1][c2 + 1] - table[r1][c2 + 1]
                             - table[r2 + 1][c1] + table[r1][c1];
            }
        }
        return answer;
    }
}
