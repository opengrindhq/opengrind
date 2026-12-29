class Solution {
    public int minCostCover(int n, int[][] orders) {
        final long inf = 1L << 60;
        long[] best = new long[n + 1]; // best[k]: the cheapest way to serve the first k dishes
        long[] totals = new long[orders.length];
        for (int k = 1; k <= n; k++) {
            int dish = k - 1;
            long cheapest = inf;
            // One total for each order: the cheapest cover before its first dish, plus its price.
            for (int i = 0; i < orders.length; i++) {
                int left = orders[i][0], right = orders[i][1], cost = orders[i][2];
                totals[i] = left <= dish && dish <= right ? best[left] + cost : inf;
                cheapest = Math.min(cheapest, totals[i]);
            }
            best[k] = cheapest;
        }
        return (int) best[n];
    }
}
