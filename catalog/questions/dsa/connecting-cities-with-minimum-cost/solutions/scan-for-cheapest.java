class Solution {
    public int minimumCost(int n, int[][] edges) {
        int[] group = new int[n + 1];
        for (int i = 0; i <= n; i++) group[i] = i;
        int total = 0, joined = 0;
        while (joined < n - 1) {
            int[] best = null;
            for (int[] road : edges) {
                int u = road[0], v = road[1], cost = road[2];
                if (group[u] != group[v] && (best == null || cost < best[2])) {
                    best = road;
                }
            }
            if (best == null) return -1;
            int u = best[0], v = best[1], cost = best[2];
            int oldLabel = group[v], newLabel = group[u];
            for (int city = 1; city <= n; city++) {
                if (group[city] == oldLabel) group[city] = newLabel;
            }
            total += cost;
            joined++;
        }
        return total;
    }
}
