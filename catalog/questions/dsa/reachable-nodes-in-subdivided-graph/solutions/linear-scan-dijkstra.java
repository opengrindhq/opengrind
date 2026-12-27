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
        boolean[] done = new boolean[n];
        for (int round = 0; round < n; round++) {
            // Pick the closest node not yet settled by scanning them all.
            int node = -1;
            for (int i = 0; i < n; i++) {
                if (!done[i] && dist[i] < INF && (node == -1 || dist[i] < dist[node])) node = i;
            }
            if (node == -1) break;
            done[node] = true;
            for (long[] edge : adj.get(node)) {
                int nxt = (int) edge[0];
                long steps = edge[1];
                long arrival = dist[node] + steps;
                if (arrival < dist[nxt]) dist[nxt] = arrival;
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
