class Solution {
    private int rows, cols;
    private boolean[][] visited;
    private int[][] grid;

    public int getMaximumGold(int[][] grid) {
        this.grid = grid;
        rows = grid.length;
        cols = grid[0].length;
        visited = new boolean[rows][cols];
        int answer = 0;
        for (int row = 0; row < rows; row++) {
            for (int col = 0; col < cols; col++) {
                if (grid[row][col] > 0) {
                    int total = bestFrom(row, col, grid[row][col]);
                    answer = Math.max(answer, total);
                }
            }
        }
        return answer;
    }

    // The most gold a walk can collect from (r, c) onward. The cell is marked while its branch
    // is explored, then unmarked so other routes can use it.
    private int bestFrom(int r, int c, int gold) {
        visited[r][c] = true;
        int best = 0;
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        for (int d = 0; d < 4; d++) {
            int nr = r + dr[d], nc = c + dc[d];
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] > 0 && !visited[nr][nc]) {
                best = Math.max(best, bestFrom(nr, nc, grid[nr][nc]));
            }
        }
        visited[r][c] = false;
        return gold + best;
    }
}
