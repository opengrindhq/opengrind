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

    private static void addEdge(List<List<Edge>> graph, int u, int v, long cap, long cost) {
        graph.get(u).add(new Edge(v, graph.get(v).size(), cap, cost));
        graph.get(v).add(new Edge(u, graph.get(u).size() - 1, 0, -cost));
    }

    public int minTransportCost(int[] supply, int[] demand, int[] hubCapacity, int[][] toHub, int[][] fromHub) {
        int n = supply.length, h = hubCapacity.length, m = demand.length;
        int N = 2 + n + 2 * h + m, S = 0, T = N - 1;
        long BIG = 1000000000000000L, INF = 1000000000000000000L;
        List<List<Edge>> graph = new ArrayList<>();
        for (int i = 0; i < N; i++) graph.add(new ArrayList<>());
        for (int i = 0; i < n; i++) {
            addEdge(graph, S, 1 + i, supply[i], 0);
            for (int j = 0; j < h; j++) addEdge(graph, 1 + i, 1 + n + j, BIG, toHub[i][j]);
        }
        for (int j = 0; j < h; j++) {
            addEdge(graph, 1 + n + j, 1 + n + h + j, hubCapacity[j], 0);
            for (int k = 0; k < m; k++) addEdge(graph, 1 + n + h + j, 1 + n + 2 * h + k, BIG, fromHub[j][k]);
        }
        for (int k = 0; k < m; k++) addEdge(graph, 1 + n + 2 * h + k, T, demand[k], 0);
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
                for (int e = 0; e < graph.get(u).size(); e++) {
                    Edge ed = graph.get(u).get(e);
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
            for (int v = T; v != S; v = pv[v]) push = Math.min(push, graph.get(pv[v]).get(pe[v]).cap);
            for (int v = T; v != S; v = pv[v]) {
                Edge ed = graph.get(pv[v]).get(pe[v]);
                ed.cap -= push;
                graph.get(v).get(ed.rev).cap += push;
            }
            flow += push;
            total += push * price;
        }
        return flow == need ? (int) total : -1;
    }
}
