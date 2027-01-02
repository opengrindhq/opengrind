class Solution {
    private static final long INF = Long.MAX_VALUE / 4;

    private long[] shortestFrom(List<long[]>[] adj, int source) {
        long[] dist = new long[adj.length];
        Arrays.fill(dist, INF);
        dist[source] = 0;
        PriorityQueue<long[]> pq = new PriorityQueue<>((x, y) -> Long.compare(x[0], y[0]));
        pq.add(new long[]{0, source});
        while (!pq.isEmpty()) {
            long[] cur = pq.poll();
            int u = (int) cur[1];
            if (cur[0] > dist[u]) continue;
            for (long[] edge : adj[u]) {
                int v = (int) edge[0];
                long nd = cur[0] + edge[1];
                if (nd < dist[v]) {
                    dist[v] = nd;
                    pq.add(new long[]{nd, v});
                }
            }
        }
        return dist;
    }

    public boolean[] markShortestEdges(int n, int[][] edges) {
        List<long[]>[] adj = new ArrayList[n];
        for (int i = 0; i < n; i++) adj[i] = new ArrayList<>();
        for (int[] e : edges) {
            adj[e[0]].add(new long[]{e[1], e[2]});
            adj[e[1]].add(new long[]{e[0], e[2]});
        }
        long[] fromStart = shortestFrom(adj, 0);
        long[] fromEnd = shortestFrom(adj, n - 1);
        boolean[] answer = new boolean[edges.length];
        long best = fromStart[n - 1];
        if (best >= INF) return answer;
        for (int i = 0; i < edges.length; i++) {
            int a = edges[i][0], b = edges[i][1], w = edges[i][2];
            long oneWay = fromStart[a] + w + fromEnd[b];
            long otherWay = fromStart[b] + w + fromEnd[a];
            answer[i] = oneWay == best || otherWay == best;
        }
        return answer;
    }
}
