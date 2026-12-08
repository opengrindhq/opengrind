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
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] > 0) {
                    answer = Math.max(answer, bestFrom(r, c));
                }
            }
        }
        return answer;
    }

    // The most gold a walk can collect from (r, c) onward. The cell is marked while its branch
    // is explored, then unmarked so other routes can use it.
    private int bestFrom(int r, int c) {
        visited[r][c] = true;
        int best = 0;
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        for (int d = 0; d < 4; d++) {
            int nr = r + dr[d], nc = c + dc[d];
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] > 0 && !visited[nr][nc]) {
                best = Math.max(best, bestFrom(nr, nc));
            }
        }
        visited[r][c] = false;
        return grid[r][c] + best;
    }
}
