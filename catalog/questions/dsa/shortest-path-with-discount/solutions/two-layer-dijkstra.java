class Solution {
    public long shortestWithDiscount(int n, int[][] edges) {
        List<int[]>[] adj = new ArrayList[n + 1];
        for (int i = 0; i <= n; i++) adj[i] = new ArrayList<>();
        for (int[] e : edges) adj[e[0]].add(new int[]{e[1], e[2]});
        long INF = Long.MAX_VALUE / 4;
        // dist[node][0]: coupon unused. dist[node][1]: coupon spent.
        long[][] dist = new long[n + 1][2];
        for (long[] row : dist) Arrays.fill(row, INF);
        dist[1][0] = 0;
        PriorityQueue<long[]> pq = new PriorityQueue<>((x, y) -> Long.compare(x[0], y[0]));
        pq.add(new long[]{0, 1, 0});
        while (!pq.isEmpty()) {
            long[] cur = pq.poll();
            long d = cur[0];
            int u = (int) cur[1];
            int used = (int) cur[2];
            if (d > dist[u][used]) continue;
            for (int[] e : adj[u]) {
                int v = e[0];
                long w = e[1];
                if (d + w < dist[v][used]) {
                    dist[v][used] = d + w;
                    pq.add(new long[]{d + w, v, used});
                }
                if (used == 0 && d + w / 2 < dist[v][1]) {
                    dist[v][1] = d + w / 2;
                    pq.add(new long[]{d + w / 2, v, 1});
                }
            }
        }
        return Math.min(dist[n][0], dist[n][1]);
    }
}
