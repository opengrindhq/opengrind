class Solution {
    public int minCostToReach(int[][] grid, int x, int y) {
        int rows = grid.length, cols = grid[0].length;
        if (grid[0][0] == 0) return -1;
        int INF = 1000000000;
        int[][] dist = new int[rows][cols];
        for (int[] row : dist) Arrays.fill(row, INF);
        int[] dr = {0, 0, 1, -1};
        int[] dc = {1, -1, 0, 0};
        Deque<int[]> dq = new ArrayDeque<>();
        dist[0][0] = 0;
        dq.addLast(new int[]{0, 0});
        while (!dq.isEmpty()) {
            int[] cur = dq.pollFirst();
            int r = cur[0], c = cur[1];
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] == 0) continue;
                int w = dr[k] != 0 ? 1 : 0;
                int nd = dist[r][c] + w;
                if (nd < dist[nr][nc]) {
                    dist[nr][nc] = nd;
                    if (w == 0) dq.addFirst(new int[]{nr, nc});
                    else dq.addLast(new int[]{nr, nc});
                }
            }
        }
        return dist[x][y] < INF ? dist[x][y] : -1;
    }
}
