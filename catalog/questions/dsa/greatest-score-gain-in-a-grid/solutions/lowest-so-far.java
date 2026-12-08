class Solution {
    public int greatestScoreGain(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        final int INF = Integer.MAX_VALUE;
        int[][] lowest = new int[m][n];
        int best = Integer.MIN_VALUE;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                int before = INF;
                if (i > 0) before = Math.min(before, lowest[i - 1][j]);
                if (j > 0) before = Math.min(before, lowest[i][j - 1]);
                if (before != INF) best = Math.max(best, grid[i][j] - before);
                lowest[i][j] = Math.min(grid[i][j], before);
            }
        }
        return best;
    }
}
