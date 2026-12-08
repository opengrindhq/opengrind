class Solution {
    public long minProductPath(int n, int[][] edges, int src, int dest) {
        List<List<int[]>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) adj.get(e[0]).add(new int[]{e[1], e[2]});
        long[] best = new long[n];
        Arrays.fill(best, -1);
        boolean[] done = new boolean[n];
        PriorityQueue<long[]> pq = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        best[src] = 1;
        pq.add(new long[]{1, src});
        while (!pq.isEmpty()) {
            long[] top = pq.poll();
            long prod = top[0];
            int u = (int) top[1];
            if (done[u]) continue;
            done[u] = true;
            if (u == dest) return prod;
            for (int[] e : adj.get(u)) {
                int v = e[0];
                long next = prod * e[1];
                if (!done[v] && (best[v] < 0 || next < best[v])) {
                    best[v] = next;
                    pq.add(new long[]{next, v});
                }
            }
        }
        return -1;
    }
}
