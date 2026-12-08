class Solution {
    public long[] minCostFromEachCity(int n, int[][] roads, int[] appleCost, int k) {
        List<List<long[]>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] r : roads) {
            long cost = (long) (k + 1) * r[2];
            adj.get(r[0]).add(new long[]{r[1], cost});
            adj.get(r[1]).add(new long[]{r[0], cost});
        }
        long[] dist = new long[n];
        PriorityQueue<long[]> pq = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        for (int i = 0; i < n; i++) {
            dist[i] = appleCost[i];
            pq.add(new long[]{dist[i], i});
        }
        while (!pq.isEmpty()) {
            long[] cur = pq.poll();
            int u = (int) cur[1];
            if (cur[0] > dist[u]) continue;
            for (long[] e : adj.get(u)) {
                int v = (int) e[0];
                long nd = dist[u] + e[1];
                if (nd < dist[v]) {
                    dist[v] = nd;
                    pq.add(new long[]{nd, v});
                }
            }
        }
        return dist;
    }
}
