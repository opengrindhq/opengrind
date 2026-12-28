class Solution {
    public int minCost(int[] cost, int[] roads, int src, int dst) {
        int n = cost.length;
        List<List<int[]>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int k = 0; k < roads.length; k += 3) {
            adj.get(roads[k]).add(new int[]{roads[k + 1], roads[k + 2]});
            adj.get(roads[k + 1]).add(new int[]{roads[k], roads[k + 2]});
        }
        // phase 0: pass unused; 1: just used, on the step into this city, so leaving it costs double; 2: pass spent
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
            // each move: the phase in the next city, and what leaving this one costs
            long[][] moves;
            if (phase == 0) {
                moves = new long[][]{{0, cost[u]}, {1, 0}};
            } else if (phase == 1) {
                moves = new long[][]{{2, 2L * cost[u]}};
            } else {
                moves = new long[][]{{2, cost[u]}};
            }
            for (int[] road : adj.get(u)) {
                int v = road[0];
                long toll = road[1];
                for (long[] move : moves) {
                    int nxt = (int) move[0];
                    long leave = move[1];
                    long nd = d + leave + toll;
                    if (nd < best[v][nxt]) {
                        best[v][nxt] = nd;
                        pq.add(new long[]{nd, v, nxt});
                    }
                }
            }
        }
        return -1;
    }
}
