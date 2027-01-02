class Solution {
    public int greatestScoreGain(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        final int INF = Integer.MAX_VALUE;
        int[][] lowest = new int[m][n];
        int best = Integer.MIN_VALUE;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                // The rectangles above and to the left together cover every cell a move here can start from.
                int above = i > 0 ? lowest[i - 1][j] : INF;
                int left = j > 0 ? lowest[i][j - 1] : INF;
                int before = Math.min(above, left);
                if (before < INF) {
                    int gain = grid[i][j] - before;
                    best = Math.max(best, gain);
                }
                lowest[i][j] = Math.min(grid[i][j], before);
            }
        }
        return best;
    }
}
