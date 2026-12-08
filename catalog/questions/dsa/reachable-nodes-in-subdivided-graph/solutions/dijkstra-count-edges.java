class Solution {
    public int reachableNodes(int[][] edges, int maxMoves, int n) {
        List<List<long[]>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            // Crossing an edge takes cnt + 1 steps through its chain.
            adj.get(e[0]).add(new long[]{e[1], e[2] + 1});
            adj.get(e[1]).add(new long[]{e[0], e[2] + 1});
        }
        long inf = 1L << 60;
        long[] dist = new long[n];
        Arrays.fill(dist, inf);
        dist[0] = 0;
        PriorityQueue<long[]> heap = new PriorityQueue<>(Comparator.comparingLong(a -> a[0]));
        heap.add(new long[]{0, 0});
        while (!heap.isEmpty()) {
            long[] top = heap.poll();
            long d = top[0];
            int u = (int) top[1];
            if (d > dist[u]) continue;
            for (long[] edge : adj.get(u)) {
                int v = (int) edge[0];
                long nd = d + edge[1];
                if (nd < dist[v]) {
                    dist[v] = nd;
                    heap.add(new long[]{nd, v});
                }
            }
        }
        long reachable = 0;
        for (long d : dist) {
            if (d <= maxMoves) reachable++;
        }
        for (int[] e : edges) {
            long fromU = Math.max(0L, maxMoves - dist[e[0]]);
            long fromV = Math.max(0L, maxMoves - dist[e[1]]);
            reachable += Math.min((long) e[2], fromU + fromV);
        }
        return (int) reachable;
    }
}
