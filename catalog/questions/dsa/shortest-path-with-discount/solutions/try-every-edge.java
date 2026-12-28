class Solution {
    public long shortestWithDiscount(int n, int[][] edges) {
        int[] prices = new int[edges.length];
        for (int i = 0; i < edges.length; i++) prices[i] = edges[i][2];
        // First the walk that uses no coupon at all.
        long best = cheapest(n, edges, prices);
        for (int i = 0; i < edges.length; i++) {
            int w = edges[i][2];
            int half = w / 2;
            prices[i] = half;
            long cost = cheapest(n, edges, prices);
            best = Math.min(best, cost);
            prices[i] = w;
        }
        return best;
    }

    // Plain cheapest route from node 1 to node n, where edge i costs prices[i].
    private long cheapest(int n, int[][] edges, int[] prices) {
        List<List<int[]>> adj = new ArrayList<>();
        for (int i = 0; i <= n; i++) adj.add(new ArrayList<>());
        for (int i = 0; i < edges.length; i++) adj.get(edges[i][0]).add(new int[]{edges[i][1], prices[i]});
        long INF = Long.MAX_VALUE / 4;
        long[] dist = new long[n + 1];
        Arrays.fill(dist, INF);
        dist[1] = 0;
        PriorityQueue<long[]> heap = new PriorityQueue<>((x, y) -> Long.compare(x[0], y[0]));
        heap.add(new long[]{0, 1});
        while (!heap.isEmpty()) {
            long[] entry = heap.poll();
            long d = entry[0];
            int a = (int) entry[1];
            if (d > dist[a]) continue;
            for (int[] next : adj.get(a)) {
                int b = next[0];
                int price = next[1];
                if (d + price < dist[b]) {
                    dist[b] = d + price;
                    heap.add(new long[]{d + price, b});
                }
            }
        }
        return dist[n];
    }
}
