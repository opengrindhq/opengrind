class Solution {
    public int countUnguarded(int m, int n, int[][] guards, int[][] walls) {
        // 0 empty, 1 guard, 2 wall, 3 empty cell seen by a guard
        int[][] grid = new int[m][n];
        for (int[] w : walls) grid[w[0]][w[1]] = 2;
        for (int[] g : guards) grid[g[0]][g[1]] = 1;
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        for (int[] g : guards) {
            for (int d = 0; d < 4; d++) {
                int r = g[0] + dr[d], c = g[1] + dc[d];
                while (r >= 0 && r < m && c >= 0 && c < n && grid[r][c] != 1 && grid[r][c] != 2) {
                    grid[r][c] = 3;
                    r += dr[d];
                    c += dc[d];
                }
            }
        }
        int count = 0;
        for (int[] row : grid)
            for (int v : row)
                if (v == 0) count++;
        return count;
    }
}
