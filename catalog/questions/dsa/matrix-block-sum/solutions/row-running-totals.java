class Solution {
    public int[][] matrixBlockSum(int[][] mat, int k) {
        int m = mat.length, n = mat[0].length;
        int[][] rowTotals = new int[m][n + 1];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                rowTotals[r][c + 1] = rowTotals[r][c] + mat[r][c];
            }
        }
        int[][] answer = new int[m][n];
        for (int i = 0; i < m; i++) {
            int r1 = Math.max(0, i - k), r2 = Math.min(m - 1, i + k);
            for (int j = 0; j < n; j++) {
                int c1 = Math.max(0, j - k), c2 = Math.min(n - 1, j + k);
                int total = 0;
                for (int r = r1; r <= r2; r++) {
                    total += rowTotals[r][c2 + 1] - rowTotals[r][c1];
                }
                answer[i][j] = total;
            }
        }
        return answer;
    }
}
