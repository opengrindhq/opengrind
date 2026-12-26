class Solution {
    public int paintWalls(int[] cost, int[] time) {
        int n = cost.length;
        long INF = Long.MAX_VALUE / 4;

        // best[c]: the cheapest set of paid walls so far that covers c walls, capped at n
        long[] best = new long[n + 1];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int i = 0; i < n; i++) {
            int gain = time[i] + 1;
            // Going from high coverage to low means each wall is used at most once.
            for (int covered = n; covered >= 0; covered--) {
                if (best[covered] == INF) continue;
                int reach = Math.min(n, covered + gain);
                long total = best[covered] + cost[i];
                best[reach] = Math.min(best[reach], total);
            }
        }
        return (int) best[n];
    }
}
