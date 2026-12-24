class Solution {
    private static final int[][] DIRS = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
    private char[][] grid;
    private boolean[][] seen;
    private int m, n;
    private int best;

    public int shortestPathToFood(char[][] grid) {
        this.grid = grid;
        m = grid.length;
        n = grid[0].length;
        best = -1;
        seen = new boolean[m][n];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == '*') walk(r, c, 0);
            }
        }
        return best;
    }

    private void walk(int r, int c, int steps) {
        if (grid[r][c] == '#') {
            if (best == -1 || steps < best) best = steps;
            return;
        }
        seen[r][c] = true;
        for (int[] d : DIRS) {
            int nr = r + d[0], nc = c + d[1];
            if (nr >= 0 && nr < m && nc >= 0 && nc < n && !seen[nr][nc] && grid[nr][nc] != 'X') {
                walk(nr, nc, steps + 1);
            }
        }
        seen[r][c] = false;  // another route may need this cell
    }
}
