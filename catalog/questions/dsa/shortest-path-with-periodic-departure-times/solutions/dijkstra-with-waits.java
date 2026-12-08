class Solution {
    public long earliestArrival(int n, int[][] edges, int[] periods, int src, int des) {
        List<int[]>[] adj = new ArrayList[n];
        for (int i = 0; i < n; i++) adj[i] = new ArrayList<>();
        for (int[] e : edges) {
            adj[e[0]].add(new int[]{e[1], e[2]});
            adj[e[1]].add(new int[]{e[0], e[2]});
        }
        long inf = 1L << 62;
        long[] best = new long[n];
        Arrays.fill(best, inf);
        best[src] = 0;
        PriorityQueue<long[]> pq = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        pq.add(new long[]{0, src});
        while (!pq.isEmpty()) {
            long[] top = pq.poll();
            long t = top[0];
            int u = (int) top[1];
            if (t > best[u]) continue;
            if (u == des) return t;
            long p = periods[u];
            long leave = (t + p - 1) / p * p;
            for (int[] nb : adj[u]) {
                long arrive = leave + nb[1];
                if (arrive < best[nb[0]]) {
                    best[nb[0]] = arrive;
                    pq.add(new long[]{arrive, nb[0]});
                }
            }
        }
        return -1;
    }
}
