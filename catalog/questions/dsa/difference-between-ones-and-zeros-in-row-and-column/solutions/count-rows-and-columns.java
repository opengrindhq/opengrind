class Solution {
    public int[][] onesMinusZeros(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        // First pass: count the ones in every row and every column, once.
        int[] rowOnes = new int[m];
        int[] colOnes = new int[n];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                rowOnes[r] += grid[r][c];
                colOnes[c] += grid[r][c];
            }
        }
        // Second pass: a line's part is its ones minus its zeros. A row has n cells, a column has m.
        int[][] diff = new int[m][n];
        for (int r = 0; r < m; r++) {
            int rowZeros = n - rowOnes[r];
            int rowPart = rowOnes[r] - rowZeros;
            for (int c = 0; c < n; c++) {
                int colZeros = m - colOnes[c];
                int colPart = colOnes[c] - colZeros;
                diff[r][c] = rowPart + colPart;
            }
        }
        return diff;
    }
}
