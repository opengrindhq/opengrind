class Solution {
    public int networkDelayTime(int[][] times, int n, int k) {
        final int INF = 1 << 30;
        List<List<int[]>> adj = new ArrayList<>();
        for (int i = 0; i <= n; i++) adj.add(new ArrayList<>());
        for (int[] e : times) adj.get(e[0]).add(new int[]{e[1], e[2]});
        int[] best = new int[n + 1];
        Arrays.fill(best, INF);
        boolean[] done = new boolean[n + 1];
        best[k] = 0;
        for (int round = 0; round < n; round++) {
            // Settle the unsettled node with the smallest known time; no later link can make it smaller.
            int u = -1;
            for (int node = 1; node <= n; node++)
                if (!done[node] && best[node] < INF && (u == -1 || best[node] < best[u])) u = node;
            if (u == -1) break;
            done[u] = true;
            for (int[] e : adj.get(u)) {
                int v = e[0], w = e[1];
                int arrival = best[u] + w;
                if (arrival < best[v]) best[v] = arrival;
            }
        }
        int worst = 0;
        for (int node = 1; node <= n; node++) worst = Math.max(worst, best[node]);
        return worst == INF ? -1 : worst;
    }
}
