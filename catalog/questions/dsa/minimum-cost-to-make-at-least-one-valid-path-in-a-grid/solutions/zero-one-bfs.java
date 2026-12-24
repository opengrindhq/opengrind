class Solution {
    public int minCost(int[][] grid) {
        int m = grid.length;
        int n = grid[0].length;
        int[][] dist = new int[m][n];
        for (int i = 0; i < m; i++) {
            Arrays.fill(dist[i], Integer.MAX_VALUE);
        }
        dist[0][0] = 0;
        ArrayDeque<int[]> q = new ArrayDeque<>();  // cost, row, column
        q.add(new int[]{0, 0, 0});

        int[] dr = {0, 0, 1, -1};
        int[] dc = {1, -1, 0, 0};

        while (!q.isEmpty()) {
            int[] entry = q.pollFirst();
            int cost = entry[0];
            int r = entry[1];
            int c = entry[2];
            if (r == m - 1 && c == n - 1) {
                return cost;
            }

            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d];
                int nc = c + dc[d];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n) {
                    int weight = (grid[r][c] == d + 1) ? 0 : 1;
                    int newCost = cost + weight;
                    if (newCost < dist[nr][nc]) {
                        dist[nr][nc] = newCost;
                        if (weight == 0) {
                            q.addFirst(new int[]{newCost, nr, nc});
                        } else {
                            q.addLast(new int[]{newCost, nr, nc});
                        }
                    }
                }
            }
        }
        return dist[m - 1][n - 1];
    }
}
