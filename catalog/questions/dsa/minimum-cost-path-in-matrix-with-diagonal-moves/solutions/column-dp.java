class Solution {
    public int minPathCost(int[][] grid) {
        int n = grid.length, m = grid[0].length;
        final int INF = 1000000000;
        int[] best = new int[n];
        Arrays.fill(best, INF);
        best[n - 1] = grid[n - 1][0];
        for (int c = 1; c < m; c++) {
            int[] next = new int[n];
            for (int r = 0; r < n; r++) {
                int cheapest = INF;
                for (int pr = r - 1; pr <= r + 1; pr++) {
                    if (pr >= 0 && pr < n) cheapest = Math.min(cheapest, best[pr]);
                }
                next[r] = cheapest < INF ? cheapest + grid[r][c] : INF;
            }
            best = next;
        }
        return best[n - 1];
    }
}
