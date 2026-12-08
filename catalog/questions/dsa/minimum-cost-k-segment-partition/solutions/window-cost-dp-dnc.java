class Solution {
    private static final long INF = Long.MAX_VALUE / 4;
    private long[] layer;
    private long[] nxt;
    private long[][] cost;

    public int minSplitCost(int[] taskIds, int k) {
        int n = taskIds.length;
        int[] prev = new int[n];
        Map<Integer, Integer> lastSeen = new HashMap<>();
        for (int r = 0; r < n; r++) {
            prev[r] = lastSeen.getOrDefault(taskIds[r], -1);
            lastSeen.put(taskIds[r], r);
        }
        cost = new long[n][n];
        for (int l = 0; l < n; l++) {
            long running = 0;
            for (int r = l; r < n; r++) {
                if (prev[r] >= l) running += r - prev[r];
                cost[l][r] = running;
            }
        }
        layer = new long[n + 1];
        Arrays.fill(layer, INF);
        for (int m = 1; m <= n; m++) layer[m] = cost[0][m - 1];
        for (int j = 2; j <= k; j++) {
            nxt = new long[n + 1];
            Arrays.fill(nxt, INF);
            fill(j, n, j - 1, n - 1);
            layer = nxt;
        }
        return (int) layer[n];
    }

    private void fill(int lo, int hi, int optLo, int optHi) {
        if (lo > hi) return;
        int mid = (lo + hi) / 2;
        long bestVal = INF;
        int bestS = optLo;
        for (int s = optLo; s <= Math.min(optHi, mid - 1); s++) {
            long v = layer[s] + cost[s][mid - 1];
            if (v < bestVal) { bestVal = v; bestS = s; }
        }
        nxt[mid] = bestVal;
        fill(lo, mid - 1, optLo, bestS);
        fill(mid + 1, hi, bestS, optHi);
    }
}
