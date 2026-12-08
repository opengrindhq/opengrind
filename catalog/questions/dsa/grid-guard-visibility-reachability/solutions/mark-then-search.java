class Solution {
    public boolean canReach(int[][] grid, int targetRow, int targetCol) {
        int n = grid.length, m = grid[0].length;
        boolean[][] seen = new boolean[n][m];
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < m; c++) {
                if (grid[r][c] != 2) continue;
                for (int d = 0; d < 4; d++) {
                    int rr = r + dr[d], cc = c + dc[d];
                    while (rr >= 0 && rr < n && cc >= 0 && cc < m && grid[rr][cc] == 0) {
                        seen[rr][cc] = true;
                        rr += dr[d];
                        cc += dc[d];
                    }
                }
            }
        }
        if (grid[targetRow][targetCol] != 0 || seen[targetRow][targetCol]) return false;
        boolean[][] visited = new boolean[n][m];
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        int[][] corners = {{0, 0}, {0, m - 1}, {n - 1, 0}, {n - 1, m - 1}};
        for (int[] corner : corners) {
            int r = corner[0], c = corner[1];
            if (grid[r][c] == 0 && !seen[r][c] && !visited[r][c]) {
                visited[r][c] = true;
                queue.add(new int[]{r, c});
            }
        }
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            if (cur[0] == targetRow && cur[1] == targetCol) return true;
            for (int d = 0; d < 4; d++) {
                int nr = cur[0] + dr[d], nc = cur[1] + dc[d];
                if (nr >= 0 && nr < n && nc >= 0 && nc < m && !visited[nr][nc] && grid[nr][nc] == 0 && !seen[nr][nc]) {
                    visited[nr][nc] = true;
                    queue.add(new int[]{nr, nc});
                }
            }
        }
        return false;
    }
}
