class Solution {
    public boolean canReach(int[][] grid, int targetRow, int targetCol) {
        int n = grid.length, m = grid[0].length;
        int[][] ways = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        boolean[][] safe = new boolean[n][m];
        // Each empty cell looks along four lines. It is safe when no look ends at a guard.
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < m; c++) {
                if (grid[r][c] != 0) continue;
                List<int[]> stops = new ArrayList<>(); // where each look from this cell ended
                boolean guarded = false;
                for (int[] way : ways) {
                    int dr = way[0], dc = way[1];
                    int rr = r + dr, cc = c + dc;
                    while (rr >= 0 && rr < n && cc >= 0 && cc < m && grid[rr][cc] == 0) {
                        rr += dr;
                        cc += dc;
                    }
                    stops.add(new int[]{rr, cc});
                    if (rr >= 0 && rr < n && cc >= 0 && cc < m && grid[rr][cc] == 2) {
                        guarded = true;
                        break;
                    }
                }
                safe[r][c] = !guarded;
            }
        }
        // Enter at every safe corner and spread over safe cells only.
        if (!safe[targetRow][targetCol]) return false;
        boolean[][] visited = new boolean[n][m];
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        int[][] corners = {{0, 0}, {0, m - 1}, {n - 1, 0}, {n - 1, m - 1}};
        for (int[] corner : corners) {
            int row = corner[0], col = corner[1];
            if (safe[row][col] && !visited[row][col]) {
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
                if (nr >= 0 && nr < n && nc >= 0 && nc < m && !visited[nr][nc] && safe[nr][nc]) {
                    visited[nr][nc] = true;
                    added.add(new int[]{nr, nc});
                }
            }
            queue.addAll(added);
        }
        return false;
    }
}
