class Solution {
    private int[][] grid;
    private boolean[][] used;
    private int n;
    private int best;

    public int shortestPathBinaryMatrix(int[][] grid) {
        this.grid = grid;
        n = grid.length;
        if (grid[0][0] == 1 || grid[n - 1][n - 1] == 1) return -1;
        best = -1;
        used = new boolean[n][n];
        walk(0, 0, 1);
        return best;
    }

    private void walk(int r, int c, int squares) {
        if (r == n - 1 && c == n - 1) {
            if (best == -1 || squares < best) best = squares;
            return;
        }
        used[r][c] = true;
        for (int dr = -1; dr <= 1; dr++) {
            for (int dc = -1; dc <= 1; dc++) {
                int nr = r + dr, nc = c + dc;
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && !used[nr][nc] && grid[nr][nc] == 0) {
                    walk(nr, nc, squares + 1);
                }
            }
        }
        used[r][c] = false;
    }
}
