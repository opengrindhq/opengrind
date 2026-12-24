class Solution {
    public int minCost(int[][] grid) {
        int m = grid.length;
        int n = grid[0].length;
        int[][] dist = new int[m][n];
        for (int i = 0; i < m; i++) {
            Arrays.fill(dist[i], Integer.MAX_VALUE);
        }
        dist[0][0] = 0;

        int[] dr = {0, 0, 1, -1};
        int[] dc = {1, -1, 0, 0};

        for (int roundNo = 1; roundNo <= m * n; roundNo++) {
            int[][] newDist = new int[m][];
            for (int i = 0; i < m; i++) {
                newDist[i] = dist[i].clone();
            }
            boolean changed = false;
            for (int r = 0; r < m; r++) {
                for (int c = 0; c < n; c++) {
                    if (dist[r][c] == Integer.MAX_VALUE) continue;
                    int curDir = grid[r][c];
                    for (int d = 0; d < 4; d++) {
                        int nr = r + dr[d];
                        int nc = c + dc[d];
                        if (nr >= 0 && nr < m && nc >= 0 && nc < n) {
                            int weight = (curDir == d + 1) ? 0 : 1;
                            if (dist[r][c] + weight < newDist[nr][nc]) {
                                newDist[nr][nc] = dist[r][c] + weight;
                                changed = true;
                            }
                        }
                    }
                }
            }
            dist = newDist;
            if (!changed) break;
        }
        return dist[m - 1][n - 1];
    }
}
