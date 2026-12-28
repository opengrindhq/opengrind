class Solution {
    public int countRestrictedPaths(int n, int[][] edges) {
        final long MOD = 1_000_000_007L;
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

        // Nodes nearest to node n are finished first, so every neighbour that is strictly nearer is ready.
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i + 1;
        Arrays.sort(order, (a, b) -> Long.compare(dist[a], dist[b]));
        long[] ways = new long[n + 1];
        ways[n] = 1;
        for (int node : order) {
            for (int[] edge : graph.get(node)) {
                int nxt = edge[0];
                if (dist[nxt] < dist[node]) {
                    ways[node] = (ways[node] + ways[nxt]) % MOD;
                }
            }
        }
        return (int) ways[1];
    }
}
