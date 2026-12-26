class Solution {
    private List<int[]> burning;
    private int never;

    // Nothing blocks the fire, so a cell's fire time is the number of steps to the nearest burning cell.
    private int fireTime(int r, int c) {
        if (burning.isEmpty()) return never;
        int[] away = new int[burning.size()];
        for (int i = 0; i < away.length; i++) {
            int[] b = burning.get(i);
            away[i] = Math.abs(r - b[0]) + Math.abs(c - b[1]);
        }
        return Arrays.stream(away).min().getAsInt();
    }

    public int escapeTime(int[][] grid, int x, int y) {
        int n = grid.length, m = grid[0].length;
        never = n * m + 1;
        burning = new ArrayList<>();
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < m; c++) {
                if (grid[r][c] == 0) burning.add(new int[]{r, c});
            }
        }
        int[][] steps = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        int[][] dist = new int[n][m];
        for (int[] row : dist) Arrays.fill(row, -1);
        dist[x][y] = 0;
        ArrayDeque<int[]> queue = new ArrayDeque<>();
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
                if (nr >= 0 && nr < n && nc >= 0 && nc < m && dist[nr][nc] == -1 && arrival < fireTime(nr, nc)) {
                    dist[nr][nc] = arrival;
                    queue.add(new int[]{nr, nc});
                }
            }
        }
        return -1;
    }
}
