class Solution {
    public int[][] onesMinusZeros(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        int[] rowOnes = new int[m];
        int[] colOnes = new int[n];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                rowOnes[r] += grid[r][c];
                colOnes[c] += grid[r][c];
            }
        }
        int[][] diff = new int[m][n];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                diff[r][c] = rowOnes[r] + colOnes[c] - (n - rowOnes[r]) - (m - colOnes[c]);
            }
        }
        return diff;
    }
}
