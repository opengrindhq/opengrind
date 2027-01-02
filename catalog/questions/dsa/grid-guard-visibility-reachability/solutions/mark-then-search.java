class Solution {
    public boolean canReach(int[][] grid, int targetRow, int targetCol) {
        int n = grid.length, m = grid[0].length;
        int[][] ways = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        boolean[][] seen = new boolean[n][m];
        // Each guard walks outward in four directions until something stops its sight.
        List<int[]> guards = new ArrayList<>();
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < m; c++) {
                if (grid[r][c] == 2) guards.add(new int[]{r, c});
            }
        }
        for (int[] guard : guards) {
            int gr = guard[0], gc = guard[1];
            for (int[] way : ways) {
                int dr = way[0], dc = way[1];
                int rr = gr + dr, cc = gc + dc;
                while (rr >= 0 && rr < n && cc >= 0 && cc < m && grid[rr][cc] == 0) {
                    seen[rr][cc] = true;
                    rr += dr;
                    cc += dc;
                }
            }
        }
        // Enter at every safe corner and spread over safe cells only.
        if (!safe(grid, seen, targetRow, targetCol)) return false;
        boolean[][] visited = new boolean[n][m];
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        int[][] corners = {{0, 0}, {0, m - 1}, {n - 1, 0}, {n - 1, m - 1}};
        for (int[] corner : corners) {
            int row = corner[0], col = corner[1];
            if (safe(grid, seen, row, col) && !visited[row][col]) {
                visited[row][col] = true;
                queue.add(new int[]{row, col});
            }
        }
        while (!queue.isEmpty()) {
            int[] cell = queue.poll();
            int row = cell[0], col = cell[1];
            if (row == targetRow && col == targetCol) return true;
            List<int[]> added = new ArrayList<>();
            for (int[] way : ways) {
                int nr = row + way[0], nc = col + way[1];
                if (nr >= 0 && nr < n && nc >= 0 && nc < m && !visited[nr][nc] && safe(grid, seen, nr, nc)) {
                    visited[nr][nc] = true;
                    added.add(new int[]{nr, nc});
                }
            }
            queue.addAll(added);
        }
        return false;
    }

    private boolean safe(int[][] grid, boolean[][] seen, int r, int c) {
        return grid[r][c] == 0 && !seen[r][c];
    }
}
