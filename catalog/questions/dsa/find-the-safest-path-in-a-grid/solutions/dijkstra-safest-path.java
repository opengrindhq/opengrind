class Solution {
    public int maximumSafenessFactor(int[][] grid) {
        int n = grid.length;
        if (grid[0][0] == 1 || grid[n - 1][n - 1] == 1) {
            return 0;
        }

        int[][] dist = new int[n][n];
        for (int i = 0; i < n; i++) {
            Arrays.fill(dist[i], -1);
        }

        Queue<int[]> q = new ArrayDeque<>();
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 1) {
                    dist[r][c] = 0;
                    q.add(new int[]{r, c});
                }
            }
        }

        int[][] dirs = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        while (!q.isEmpty()) {
            int[] cell = q.poll();
            int r = cell[0], c = cell[1];
            int d = dist[r][c];
            for (int[] dir : dirs) {
                int nr = r + dir[0];
                int nc = c + dir[1];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && dist[nr][nc] == -1) {
                    dist[nr][nc] = d + 1;
                    q.add(new int[]{nr, nc});
                }
            }
        }

        PriorityQueue<int[]> pq = new PriorityQueue<>((a, b) -> Integer.compare(b[0], a[0]));
        int[][] maxSafe = new int[n][n];
        for (int i = 0; i < n; i++) {
            Arrays.fill(maxSafe[i], -1);
        }

        pq.add(new int[]{dist[0][0], 0, 0});
        maxSafe[0][0] = dist[0][0];

        while (!pq.isEmpty()) {
            int[] cur = pq.poll();
            int d = cur[0], r = cur[1], c = cur[2];
            if (d < maxSafe[r][c]) continue;
            if (r == n - 1 && c == n - 1) {
                return d;
            }
            for (int[] dir : dirs) {
                int nr = r + dir[0];
                int nc = c + dir[1];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n) {
                    int nxt = Math.min(d, dist[nr][nc]);
                    if (nxt > maxSafe[nr][nc]) {
                        maxSafe[nr][nc] = nxt;
                        pq.add(new int[]{nxt, nr, nc});
                    }
                }
            }
        }

        return 0;
    }
}
