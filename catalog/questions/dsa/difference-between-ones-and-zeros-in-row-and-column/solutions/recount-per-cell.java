class Solution {
    public int[][] onesMinusZeros(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        int[][] diff = new int[m][n];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                // Every cell counts its whole row and its whole column again.
                int rowOnes = 0, colOnes = 0;
                for (int k = 0; k < n; k++) rowOnes += grid[r][k];
                for (int k = 0; k < m; k++) colOnes += grid[k][c];
                int rowPart = rowOnes - (n - rowOnes);
                int colPart = colOnes - (m - colOnes);
                diff[r][c] = rowPart + colPart;
            }
        }
        return diff;
    }
}
