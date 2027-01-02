class Solution {
    public int greatestScoreGain(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        final int INF = Integer.MAX_VALUE;
        int best = Integer.MIN_VALUE;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                // before: the lowest value among all the cells a move to (i, j) can start from.
                int before = INF;
                for (int a = 0; a <= i; a++) {
                    for (int b = 0; b <= j; b++) {
                        if (a < i || b < j) before = Math.min(before, grid[a][b]);
                    }
                }
                if (before < INF) {
                    int gain = grid[i][j] - before;
                    best = Math.max(best, gain);
                }
            }
        }
        return best;
    }
}
