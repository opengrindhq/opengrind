class Solution {
    static class Edge {
        int to, rev;
        long cap, cost;

        Edge(int to, int rev, long cap, long cost) {
            this.to = to;
            this.rev = rev;
            this.cap = cap;
            this.cost = cost;
        }
    }

    private static void addEdge(List<List<Edge>> g, int u, int v, long cap, long cost) {
        g.get(u).add(new Edge(v, g.get(v).size(), cap, cost));
        g.get(v).add(new Edge(u, g.get(u).size() - 1, 0, -cost));
    }

    public int minTransportCost(int[] supply, int[] demand, int[] hubCapacity, int[][] toHub, int[][] fromHub) {
        int n = supply.length, h = hubCapacity.length, m = demand.length;
        int N = 2 + n + 2 * h + m, S = 0, T = N - 1;
        long BIG = 1000000000000000L, INF = 1000000000000000000L;
        List<List<Edge>> g = new ArrayList<>();
        for (int i = 0; i < N; i++) g.add(new ArrayList<>());
        for (int i = 0; i < n; i++) {
            addEdge(g, S, 1 + i, supply[i], 0);
            for (int j = 0; j < h; j++) addEdge(g, 1 + i, 1 + n + j, BIG, toHub[i][j]);
        }
        for (int j = 0; j < h; j++) {
            addEdge(g, 1 + n + j, 1 + n + h + j, hubCapacity[j], 0);
            for (int k = 0; k < m; k++) addEdge(g, 1 + n + h + j, 1 + n + 2 * h + k, BIG, fromHub[j][k]);
        }
        for (int k = 0; k < m; k++) addEdge(g, 1 + n + 2 * h + k, T, demand[k], 0);
        long need = 0;
        for (int d : demand) need += d;
        long flow = 0, total = 0;
        while (flow < need) {
            long[] dist = new long[N];
            Arrays.fill(dist, INF);
            int[] pv = new int[N], pe = new int[N];
            boolean[] inq = new boolean[N];
            ArrayDeque<Integer> q = new ArrayDeque<>();
            dist[S] = 0;
            q.add(S);
            inq[S] = true;
            while (!q.isEmpty()) {
                int u = q.poll();
                inq[u] = false;
                for (int e = 0; e < g.get(u).size(); e++) {
                    Edge ed = g.get(u).get(e);
                    if (ed.cap > 0 && dist[u] + ed.cost < dist[ed.to]) {
                        dist[ed.to] = dist[u] + ed.cost;
                        pv[ed.to] = u;
                        pe[ed.to] = e;
                        if (!inq[ed.to]) {
                            inq[ed.to] = true;
                            q.add(ed.to);
                        }
                    }
                }
            }
            long price = dist[T];
            if (price >= INF) break;
            long push = need - flow;
            for (int v = T; v != S; v = pv[v]) push = Math.min(push, g.get(pv[v]).get(pe[v]).cap);
            for (int v = T; v != S; v = pv[v]) {
                Edge ed = g.get(pv[v]).get(pe[v]);
                ed.cap -= push;
                g.get(v).get(ed.rev).cap += push;
            }
            flow += push;
            total += push * price;
        }
        return flow == need ? (int) total : -1;
    }
}
