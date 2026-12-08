class Solution {
    public int maxDistance(int[][] grid) {
        int n = grid.length;
        int[][] dist = new int[n][n];
        ArrayDeque<int[]> frontier = new ArrayDeque<>();
        int land = 0;
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                dist[r][c] = -1;
                if (grid[r][c] == 1) {
                    dist[r][c] = 0;
                    frontier.add(new int[]{r, c});
                    land++;
                }
            }
        }
        if (land == 0 || land == n * n) return -1;
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        int farthest = 0;
        while (!frontier.isEmpty()) {
            int[] cur = frontier.poll();
            for (int k = 0; k < 4; k++) {
                int nr = cur[0] + dr[k], nc = cur[1] + dc[k];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && dist[nr][nc] == -1) {
                    dist[nr][nc] = dist[cur[0]][cur[1]] + 1;
                    farthest = Math.max(farthest, dist[nr][nc]);
                    frontier.add(new int[]{nr, nc});
                }
            }
        }
        return farthest;
    }
}
