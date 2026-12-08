class Solution {
    public int minCost(int[] cost, int[] roads, int src, int dst) {
        int n = cost.length;
        List<List<int[]>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int k = 0; k < roads.length; k += 3) {
            adj.get(roads[k]).add(new int[]{roads[k + 1], roads[k + 2]});
            adj.get(roads[k + 1]).add(new int[]{roads[k], roads[k + 2]});
        }
        long INF = Long.MAX_VALUE / 4;
        long[][] best = new long[n][3];
        for (long[] row : best) Arrays.fill(row, INF);
        best[src][0] = 0;
        PriorityQueue<long[]> pq = new PriorityQueue<>((x, y) -> Long.compare(x[0], y[0]));
        pq.add(new long[]{0, src, 0});
        while (!pq.isEmpty()) {
            long[] top = pq.poll();
            long d = top[0];
            int u = (int) top[1];
            int phase = (int) top[2];
            if (d > best[u][phase]) continue;
            if (u == dst) return (int) d;
            for (int[] e : adj.get(u)) {
                int v = e[0];
                long toll = e[1];
                if (phase == 0) {
                    relax(best, pq, v, 0, d + cost[u] + toll);
                    relax(best, pq, v, 1, d + toll);
                } else if (phase == 1) {
                    relax(best, pq, v, 2, d + 2L * cost[u] + toll);
                } else {
                    relax(best, pq, v, 2, d + cost[u] + toll);
                }
            }
        }
        return -1;
    }

    private void relax(long[][] best, PriorityQueue<long[]> pq, int v, int p, long nd) {
        if (nd < best[v][p]) {
            best[v][p] = nd;
            pq.add(new long[]{nd, v, p});
        }
    }
}
