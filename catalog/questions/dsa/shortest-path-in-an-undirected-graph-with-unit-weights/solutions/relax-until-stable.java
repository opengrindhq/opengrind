class Solution {
    public int[] shortestDistances(int n, int[][] edges) {
        final int INF = 1_000_000_000;
        int[] dist = new int[n];
        Arrays.fill(dist, INF);
        dist[0] = 0;
        boolean changed = true;
        while (changed) {
            changed = false;
            for (int[] e : edges) {
                int u = e[0], v = e[1];
                if (dist[u] + 1 < dist[v]) {
                    dist[v] = dist[u] + 1;
                    changed = true;
                }
                if (dist[v] + 1 < dist[u]) {
                    dist[u] = dist[v] + 1;
                    changed = true;
                }
            }
        }
        for (int i = 0; i < n; i++) {
            if (dist[i] == INF) dist[i] = -1;
        }
        return dist;
    }
}
