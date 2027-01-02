class Solution {
    public boolean findSafeWalk(int[][] grid, int health) {
        int m = grid.length, n = grid[0].length;
        final int INF = 1000000000;
        int[][] best = new int[m][n];
        for (int[] row : best) Arrays.fill(row, INF);
        best[0][0] = grid[0][0];
        int[] di = {-1, 1, 0, 0};
        int[] dj = {0, 0, -1, 1};
        int sweep = 0;
        int lowered = 1;  // so that the first sweep runs
        while (lowered > 0) {
            sweep++;
            lowered = 0;
            for (int i = 0; i < m; i++) {
                for (int j = 0; j < n; j++) {
                    int lowest = INF;
                    for (int k = 0; k < 4; k++) {
                        int a = i + di[k], b = j + dj[k];
                        if (a < 0 || a >= m || b < 0 || b >= n) continue;
                        lowest = Math.min(lowest, best[a][b]);
                    }
                    int cost = lowest + grid[i][j];
                    if (cost < best[i][j]) {
                        best[i][j] = cost;
                        lowered++;
                    }
                }
            }
        }
        return best[m - 1][n - 1] < health;
    }
}
