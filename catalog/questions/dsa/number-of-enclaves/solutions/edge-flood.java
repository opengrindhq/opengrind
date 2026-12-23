class Solution {
    public int numEnclaves(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        boolean[][] reached = new boolean[m][n];
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        // Land on the edge can walk off in one step, so all of it is reached at the start.
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                boolean onEdge = r == 0 || r == m - 1 || c == 0 || c == n - 1;
                if (onEdge && grid[r][c] == 1) {
                    reached[r][c] = true;
                    queue.add(new int[] {r, c});
                }
            }
        }
        int[][] steps = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        while (!queue.isEmpty()) {
            int[] cell = queue.poll();
            int y = cell[0], x = cell[1];
            // Land on one of its four sides, not reached yet, can walk off through this cell.
            for (int[] step : steps) {
                int ny = y + step[0], nx = x + step[1];
                if (ny >= 0 && ny < m && nx >= 0 && nx < n && grid[ny][nx] == 1 && !reached[ny][nx]) {
                    reached[ny][nx] = true;
                    queue.add(new int[] {ny, nx});
                }
            }
        }
        int count = 0;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 1 && !reached[r][c]) count++;
            }
        }
        return count;
    }
}
