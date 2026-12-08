class Solution {
    public int shortestDistance(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        int[][] total = new int[m][n];
        int[][] reach = new int[m][n];
        int[] dr = {1, -1, 0, 0}, dc = {0, 0, 1, -1};
        int buildings = 0;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] != 1) continue;
                buildings++;
                int[][] dist = new int[m][n];
                for (int[] row : dist) Arrays.fill(row, -1);
                dist[r][c] = 0;
                Deque<int[]> queue = new ArrayDeque<>();
                queue.add(new int[]{r, c});
                while (!queue.isEmpty()) {
                    int[] cur = queue.poll();
                    int x = cur[0], y = cur[1];
                    for (int k = 0; k < 4; k++) {
                        int nx = x + dr[k], ny = y + dc[k];
                        if (nx < 0 || ny < 0 || nx >= m || ny >= n) continue;
                        if (grid[nx][ny] != 0 || dist[nx][ny] != -1) continue;
                        dist[nx][ny] = dist[x][y] + 1;
                        total[nx][ny] += dist[nx][ny];
                        reach[nx][ny]++;
                        queue.add(new int[]{nx, ny});
                    }
                }
            }
        }

        int best = -1;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 0 && reach[r][c] == buildings) {
                    if (best == -1 || total[r][c] < best) best = total[r][c];
                }
            }
        }
        return best;
    }
}
