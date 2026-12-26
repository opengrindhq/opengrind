class Solution {
    public int escapeTime(int[][] grid, int x, int y) {
        int n = grid.length, m = grid[0].length;
        int never = n * m + 1;
        int[][] steps = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        // The fire time of every cell: the second it catches fire, or never.
        int[][] fire = new int[n][m];
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < m; c++) {
                fire[r][c] = never;
                if (grid[r][c] == 0) {
                    fire[r][c] = 0;
                    queue.add(new int[]{r, c});
                }
            }
        }
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            for (int[] s : steps) {
                int nr = cur[0] + s[0], nc = cur[1] + s[1];
                if (nr >= 0 && nr < n && nc >= 0 && nc < m && fire[nr][nc] == never) {
                    fire[nr][nc] = fire[cur[0]][cur[1]] + 1;
                    queue.add(new int[]{nr, nc});
                }
            }
        }

        // The person's search: a cell is entered only when the arrival is before its fire time.
        int[][] dist = new int[n][m];
        for (int[] row : dist) Arrays.fill(row, -1);
        dist[x][y] = 0;
        queue.add(new int[]{x, y});
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            int r = cur[0], c = cur[1];
            boolean onEdge = r == 0 || r == n - 1 || c == 0 || c == m - 1;
            boolean isCorner = (r == 0 || r == n - 1) && (c == 0 || c == m - 1);
            if (onEdge && !isCorner) return dist[r][c];
            int arrival = dist[r][c] + 1;
            for (int[] s : steps) {
                int nr = r + s[0], nc = c + s[1];
                if (nr >= 0 && nr < n && nc >= 0 && nc < m && dist[nr][nc] == -1 && arrival < fire[nr][nc]) {
                    dist[nr][nc] = arrival;
                    queue.add(new int[]{nr, nc});
                }
            }
        }
        return -1;
    }
}
