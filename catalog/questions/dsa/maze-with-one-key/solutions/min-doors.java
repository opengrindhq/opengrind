class Solution {
    public boolean canReachWithKey(int[][] grid) {
        int n = grid.length;
        int INF = 2;
        int[][] best = new int[n][n];
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                if (i == 0 && j == 0) {
                    best[0][0] = grid[0][0];
                    continue;
                }
                int prev = INF;
                if (i > 0) prev = Math.min(prev, best[i - 1][j]);
                if (j > 0) prev = Math.min(prev, best[i][j - 1]);
                best[i][j] = Math.min(INF, prev + grid[i][j]);
            }
        }
        return best[n - 1][n - 1] <= 1;
    }
}
