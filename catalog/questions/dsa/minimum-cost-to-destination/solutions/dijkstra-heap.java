class Solution {
    public int minCostToReach(int[][] grid, int x, int y) {
        int rows = grid.length, cols = grid[0].length;
        if (grid[0][0] == 0) return -1;
        int INF = 1000000000;
        int[][] dist = new int[rows][cols];
        for (int[] row : dist) Arrays.fill(row, INF);
        int[] dr = {0, 0, 1, -1};
        int[] dc = {1, -1, 0, 0};
        dist[0][0] = 0;
        // Each entry is cost, row, column. The smallest cost is on top.
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> Integer.compare(a[0], b[0]));
        heap.add(new int[]{0, 0, 0});
        while (!heap.isEmpty()) {
            int[] top = heap.poll();
            int d = top[0], r = top[1], c = top[2];
            if (d > dist[r][c]) continue;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] == 0) continue;
                int nd = d + (dr[k] != 0 ? 1 : 0);
                if (nd < dist[nr][nc]) {
                    dist[nr][nc] = nd;
                    heap.add(new int[]{nd, nr, nc});
                }
            }
        }
        return dist[x][y] < INF ? dist[x][y] : -1;
    }
}
