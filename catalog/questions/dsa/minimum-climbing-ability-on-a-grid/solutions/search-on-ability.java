class Solution {
    public int minClimbingAbility(char[][] grid, int startRow, int startCol, int endRow, int endCol) {
        int rows = grid.length;
        if (!reachable(grid, startRow, startCol, endRow, endCol, rows - 1)) {
            return -1;
        }
        int lo = 0, hi = rows - 1;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (reachable(grid, startRow, startCol, endRow, endCol, mid)) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return lo;
    }

    private boolean reachable(char[][] grid, int sr, int sc, int er, int ec, int k) {
        int rows = grid.length, cols = grid[0].length;
        boolean[][] seen = new boolean[rows][cols];
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        seen[sr][sc] = true;
        queue.add(new int[]{sr, sc});
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            int r = cur[0], c = cur[1];
            if (r == er && c == ec) {
                return true;
            }
            for (int i = 0; i < 4; i++) {
                int nr = r + dr[i], nc = c + dc[i];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !seen[nr][nc] && grid[nr][nc] == '.') {
                    seen[nr][nc] = true;
                    queue.add(new int[]{nr, nc});
                }
            }
            for (int d = 1; d <= Math.min(k, r); d++) {
                int nr = r - d;
                if (!seen[nr][c] && grid[nr][c] == '.') {
                    seen[nr][c] = true;
                    queue.add(new int[]{nr, c});
                }
            }
        }
        return false;
    }
}
