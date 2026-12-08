class Solution {
    private int[][] grid;
    private boolean[][] seen;
    private int rows;
    private int cols;

    public int closedIsland(int[][] grid) {
        this.grid = grid;
        rows = grid.length;
        cols = grid[0].length;
        seen = new boolean[rows][cols];

        // Land that touches the edge is never closed, so mark all of it first.
        for (int r = 0; r < rows; r++) {
            for (int c : new int[] {0, cols - 1}) {
                if (grid[r][c] == 0 && !seen[r][c]) flood(r, c);
            }
        }
        for (int c = 0; c < cols; c++) {
            for (int r : new int[] {0, rows - 1}) {
                if (grid[r][c] == 0 && !seen[r][c]) flood(r, c);
            }
        }

        // Whatever land is still unmarked is closed: one flood per island.
        int count = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 0 && !seen[r][c]) {
                    flood(r, c);
                    count++;
                }
            }
        }
        return count;
    }

    private void flood(int r0, int c0) {
        seen[r0][c0] = true;
        Deque<int[]> pending = new ArrayDeque<>();
        pending.push(new int[] {r0, c0});
        int[][] steps = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        while (!pending.isEmpty()) {
            int[] cell = pending.pop();
            for (int[] step : steps) {
                int nr = cell[0] + step[0];
                int nc = cell[1] + step[1];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] == 0 && !seen[nr][nc]) {
                    seen[nr][nc] = true;
                    pending.push(new int[] {nr, nc});
                }
            }
        }
    }
}
