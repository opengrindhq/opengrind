class Solution {
    public int minimizeInconvenience(int[][] grid) {
        int n = grid.length;
        int best = largest(distances(grid));
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 0) {
                    grid[r][c] = 1;
                    best = Math.min(best, largest(distances(grid)));
                    grid[r][c] = 0;
                }
            }
        }
        return best;
    }

    private int[][] distances(int[][] grid) {
        int n = grid.length;
        int[][] dist = new int[n][n];
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                dist[r][c] = grid[r][c] == 1 ? 0 : -1;
                if (dist[r][c] == 0) queue.add(new int[] {r, c});
            }
        }
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            int r = cur[0], c = cur[1];
            for (int dr = -1; dr <= 1; dr++) {
                for (int dc = -1; dc <= 1; dc++) {
                    int nr = r + dr, nc = c + dc;
                    if (nr >= 0 && nr < n && nc >= 0 && nc < n && dist[nr][nc] < 0) {
                        dist[nr][nc] = dist[r][c] + 1;
                        queue.add(new int[] {nr, nc});
                    }
                }
            }
        }
        return dist;
    }

    private int largest(int[][] dist) {
        int most = 0;
        for (int[] row : dist) {
            for (int d : row) most = Math.max(most, d);
        }
        return most;
    }
}
