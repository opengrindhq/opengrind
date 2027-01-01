class Solution {
    public char[][] alternatingRings(int n, int m) {
        char[][] grid = new char[n][m];
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                int up = i, down = n - 1 - i;
                int left = j, right = m - 1 - j;
                int ring = Math.min(Math.min(up, down), Math.min(left, right));
                grid[i][j] = ring % 2 == 0 ? 'X' : '0';
            }
        }
        return grid;
    }
}
