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
        PriorityQueue<long[]> heap = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        heap.add(new long[]{0, src});
        while (!heap.isEmpty()) {
            long[] top = heap.poll();
            long t = top[0];
            int u = (int) top[1];
            if (t > best[u]) continue;
            if (u == des) return t;
            long p = periods[u];
            long leave = (t + p - 1) / p * p;
            for (int[] nb : adj[u]) {
                int v = nb[0], w = nb[1];
                long arrive = leave + w;
                if (arrive < best[v]) {
                    best[v] = arrive;
                    heap.add(new long[]{arrive, v});
                }
            }
        }
        return -1;
    }
}
