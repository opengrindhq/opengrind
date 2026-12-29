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
        PriorityQueue<long[]> heap = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        for (int i = 0; i < n; i++) {
            dist[i] = appleCost[i];
            heap.add(new long[]{dist[i], i});
        }
        while (!heap.isEmpty()) {
            long[] top = heap.poll();
            long d = top[0];
            int u = (int) top[1];
            if (d > dist[u]) continue;
            for (long[] road : adj.get(u)) {
                int v = (int) road[0];
                long cost = road[1];
                long total = d + cost;
                if (total < dist[v]) {
                    dist[v] = total;
                    heap.add(new long[]{total, v});
                }
            }
        }
        return dist;
    }
}
