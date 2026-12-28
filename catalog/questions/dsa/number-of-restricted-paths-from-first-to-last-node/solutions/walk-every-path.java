class Solution {
    private static final long MOD = 1_000_000_007L;

    // Every path that keeps getting nearer, walked one at a time.
    private long walk(int node, int n, List<List<int[]>> graph, long[] dist) {
        if (node == n) return 1;
        long total = 0;
        long here = dist[node];
        for (int[] edge : graph.get(node)) {
            int nxt = edge[0];
            long there = dist[nxt];
            if (there < here) total += walk(nxt, n, graph, dist);
        }
        return total % MOD;
    }

    public int countRestrictedPaths(int n, int[][] edges) {
        List<List<int[]>> graph = new ArrayList<>();
        for (int i = 0; i <= n; i++) graph.add(new ArrayList<>());
        for (int[] e : edges) {
            graph.get(e[0]).add(new int[]{e[1], e[2]});
            graph.get(e[1]).add(new int[]{e[0], e[2]});
        }

        // Shortest weighted distance from every node to node n.
        long[] dist = new long[n + 1];
        Arrays.fill(dist, Long.MAX_VALUE / 4);
        dist[n] = 0;
        PriorityQueue<long[]> heap = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        heap.add(new long[]{0, n});
        while (!heap.isEmpty()) {
            long[] top = heap.poll();
            long d = top[0];
            int u = (int) top[1];
            if (d > dist[u]) continue; // Out of date: a shorter distance for u was already handled.
            for (int[] edge : graph.get(u)) {
                int v = edge[0];
                long through = d + edge[1];
                if (through < dist[v]) {
                    dist[v] = through;
                    heap.add(new long[]{through, v});
                }
            }
        }

        return (int) walk(1, n, graph, dist);
    }
}
