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
        PriorityQueue<long[]> pq = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        pq.add(new long[]{0, n});
        while (!pq.isEmpty()) {
            long[] top = pq.poll();
            int u = (int) top[1];
            if (top[0] > dist[u]) continue;
            for (int[] edge : graph.get(u)) {
                if (dist[u] + edge[1] < dist[edge[0]]) {
                    dist[edge[0]] = dist[u] + edge[1];
                    pq.add(new long[]{dist[edge[0]], edge[0]});
                }
            }
        }

        // Nodes nearest to node n are finished first, so every neighbour that is strictly nearer is ready.
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i + 1;
        Arrays.sort(order, (a, b) -> Long.compare(dist[a], dist[b]));
        long[] ways = new long[n + 1];
        ways[n] = 1;
        for (int u : order) {
            if (u == n) continue;
            for (int[] edge : graph.get(u)) {
                if (dist[edge[0]] < dist[u]) {
                    ways[u] = (ways[u] + ways[edge[0]]) % MOD;
                }
            }
        }
        return (int) ways[1];
    }
}
