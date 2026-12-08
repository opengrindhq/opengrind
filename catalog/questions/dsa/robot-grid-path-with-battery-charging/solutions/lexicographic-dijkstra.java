class Solution {
    public int[] minCostRoute(char[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        int sr = 0, sc = 0, tr = 0, tc = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 'S') { sr = r; sc = c; }
                else if (grid[r][c] == 'T') { tr = r; tc = c; }
            }
        }
        int[][][] best = new int[rows][cols][];
        PriorityQueue<int[]> pq = new PriorityQueue<>((a, b) -> compareCost(a, b));
        best[sr][sc] = new int[]{0, 0, 0};
        pq.add(new int[]{0, 0, 0, sr, sc});
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        while (!pq.isEmpty()) {
            int[] top = pq.poll();
            int r = top[3], c = top[4];
            if (compareCost(top, best[r][c]) > 0) continue;
            if (r == tr && c == tc) return new int[]{top[0], top[1], top[2]};
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                int charge = grid[nr][nc] == 'C' ? 1 : 0;
                int[] nxt = {top[0] + charge, top[1] + 1 - charge, top[2] + 1, nr, nc};
                if (best[nr][nc] == null || compareCost(nxt, best[nr][nc]) < 0) {
                    best[nr][nc] = new int[]{nxt[0], nxt[1], nxt[2]};
                    pq.add(nxt);
                }
            }
        }
        return new int[0];
    }

    private static int compareCost(int[] a, int[] b) {
        for (int i = 0; i < 3; i++) {
            if (a[i] != b[i]) return Integer.compare(a[i], b[i]);
        }
        return 0;
    }
}
