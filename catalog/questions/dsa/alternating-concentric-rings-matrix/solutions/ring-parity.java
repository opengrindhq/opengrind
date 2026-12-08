class Solution {
    public char[][] alternatingRings(int n, int m) {
        char[][] grid = new char[n][m];
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                int ring = Math.min(Math.min(i, j), Math.min(n - 1 - i, m - 1 - j));
                grid[i][j] = ring % 2 == 0 ? 'X' : '0';
            }
        }
        return grid;
    }
}
