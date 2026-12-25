class Solution {
    public int maxDistance(int[][] grid) {
        int n = grid.length;
        int[][] dist = new int[n][n];
        List<int[]> queue = new ArrayList<>();
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                dist[r][c] = -1;
                if (grid[r][c] == 1) {
                    dist[r][c] = 0;
                    queue.add(new int[]{r, c});
                }
            }
        }
        if (queue.isEmpty() || queue.size() == n * n) return -1;
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        int farthest = 0;
        int head = 0; // the front of the queue
        while (head < queue.size()) {
            int r = queue.get(head)[0], c = queue.get(head)[1];
            head++;
            int distance = dist[r][c] + 1;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && dist[nr][nc] == -1) {
                    dist[nr][nc] = distance;
                    farthest = Math.max(farthest, distance);
                    queue.add(new int[]{nr, nc});
                }
            }
        }
        return farthest;
    }
}
