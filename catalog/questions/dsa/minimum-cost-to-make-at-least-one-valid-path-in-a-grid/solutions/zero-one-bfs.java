class Solution {
    public int minCost(int[][] grid) {
        int m = grid.length;
        int n = grid[0].length;
        int[][] dist = new int[m][n];
        for (int i = 0; i < m; i++) {
            Arrays.fill(dist[i], Integer.MAX_VALUE);
        }
        dist[0][0] = 0;
        ArrayDeque<int[]> q = new ArrayDeque<>();
        q.add(new int[]{0, 0});

        int[] dr = {0, 0, 1, -1};
        int[] dc = {1, -1, 0, 0};

        while (!q.isEmpty()) {
            int[] curr = q.pollFirst();
            int r = curr[0];
            int c = curr[1];
            if (r == m - 1 && c == n - 1) {
                return dist[r][c];
            }

            int curDir = grid[r][c];
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d];
                int nc = c + dc[d];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n) {
                    int weight = (curDir == d + 1) ? 0 : 1;
                    int newCost = dist[r][c] + weight;
                    if (newCost < dist[nr][nc]) {
                        dist[nr][nc] = newCost;
                        if (weight == 0) {
                            q.addFirst(new int[]{nr, nc});
                        } else {
                            q.addLast(new int[]{nr, nc});
                        }
                    }
                }
            }
        }
        return dist[m - 1][n - 1];
    }
}
