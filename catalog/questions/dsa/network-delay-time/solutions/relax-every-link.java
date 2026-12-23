class Solution {
    public int networkDelayTime(int[][] times, int n, int k) {
        final int INF = 1 << 30;
        int[] best = new int[n + 1];
        Arrays.fill(best, INF);
        best[k] = 0;
        // Some fastest route has at most n - 1 links, so n - 1 passes over every link are enough.
        for (int passes = 1; passes < n; passes++) {
            boolean changed = false;
            for (int[] link : times) {
                int u = link[0], v = link[1], w = link[2];
                int arrival = best[u] + w;
                if (arrival < best[v]) {
                    best[v] = arrival;
                    changed = true;
                }
            }
            if (!changed) break;
        }
        int worst = 0;
        for (int node = 1; node <= n; node++) worst = Math.max(worst, best[node]);
        return worst == INF ? -1 : worst;
    }
}
