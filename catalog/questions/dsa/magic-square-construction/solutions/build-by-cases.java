class Solution {
    private int[][] siamese(int m) {
        int[][] grid = new int[m][m];
        int r = 0, c = m / 2;
        for (int v = 1; v <= m * m; v++) {
            grid[r][c] = v;
            int nr = (r - 1 + m) % m, nc = (c + 1) % m;
            if (grid[nr][nc] != 0) {
                nr = (r + 1) % m;
                nc = c;
            }
            r = nr;
            c = nc;
        }
        return grid;
    }

    public int[][] magicSquare(int n) {
        if (n == 2) return new int[0][0];
        if (n % 2 == 1) return siamese(n);
        if (n % 4 == 0) {
            int[][] grid = new int[n][n];
            for (int i = 0; i < n; i++) {
                for (int j = 0; j < n; j++) {
                    grid[i][j] = i * n + j + 1;
                    if ((i % 4 == 0 || i % 4 == 3) == (j % 4 == 0 || j % 4 == 3))
                        grid[i][j] = n * n + 1 - grid[i][j];
                }
            }
            return grid;
        }
        int m = n / 2, k = (n - 2) / 4;
        int[][] a = siamese(m);
        int[][] grid = new int[n][n];
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < m; j++) {
                grid[i][j] = a[i][j];
                grid[i][j + m] = a[i][j] + 2 * m * m;
                grid[i + m][j] = a[i][j] + 3 * m * m;
                grid[i + m][j + m] = a[i][j] + m * m;
            }
        }
        for (int i = 0; i < m; i++) {
            int lo = (i == m / 2) ? 1 : 0;
            int hi = (i == m / 2) ? k : k - 1;
            for (int j = 0; j < n; j++) {
                if ((j >= lo && j <= hi) || j >= n - k + 1) {
                    int t = grid[i][j];
                    grid[i][j] = grid[i + m][j];
                    grid[i + m][j] = t;
                }
            }
        }
        return grid;
    }
}
