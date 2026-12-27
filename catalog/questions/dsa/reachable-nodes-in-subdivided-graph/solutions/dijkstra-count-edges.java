class Solution {
    public int reachableNodes(int[][] edges, int maxMoves, int n) {
        List<List<long[]>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            // Crossing an edge takes cnt + 1 steps through its chain.
            adj.get(e[0]).add(new long[]{e[1], e[2] + 1});
            adj.get(e[1]).add(new long[]{e[0], e[2] + 1});
        }
        long INF = 1L << 60;
        long[] dist = new long[n];
        Arrays.fill(dist, INF);
        dist[0] = 0;
        PriorityQueue<long[]> heap = new PriorityQueue<>(Comparator.comparingLong(a -> a[0]));
        heap.add(new long[]{0, 0});
        while (!heap.isEmpty()) {
            long[] top = heap.poll();
            long d = top[0];
            int node = (int) top[1];
            if (d > dist[node]) continue; // out of date: a shorter route to this node was found after the push
            for (long[] edge : adj.get(node)) {
                int nxt = (int) edge[0];
                long steps = edge[1];
                long arrival = d + steps;
                if (arrival < dist[nxt]) {
                    dist[nxt] = arrival;
                    heap.add(new long[]{arrival, nxt});
                }
            }
        }
        long reachable = 0;
        for (long d : dist) {
            if (d <= maxMoves) reachable++;
        }
        for (int[] e : edges) {
            // Each end walks into the chain with the steps it has left, and there are only cnt new nodes.
            long cnt = e[2];
            long leftU = Math.max(0L, maxMoves - dist[e[0]]);
            long leftV = Math.max(0L, maxMoves - dist[e[1]]);
            long fromU = Math.min(cnt, leftU);
            long fromV = Math.min(cnt, leftV);
            long added = Math.min(cnt, fromU + fromV);
            reachable += added;
        }
        return (int) reachable;
    }
}
