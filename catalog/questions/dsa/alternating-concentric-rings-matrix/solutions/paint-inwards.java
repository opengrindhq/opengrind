class Solution {
    public char[][] alternatingRings(int n, int m) {
        char[][] grid = new char[n][m];
        for (int ring = 0; ring < (Math.min(n, m) + 1) / 2; ring++) {
            int bottom = n - 1 - ring;
            int right = m - 1 - ring;
            char ch = ring % 2 == 0 ? 'X' : '0';
            for (int i = ring; i <= bottom; i++) {
                for (int j = ring; j <= right; j++) {
                    grid[i][j] = ch;
                }
            }
        }
        return grid;
    }
}
