class Graph {
    private final int n;
    private final List<List<int[]>> out = new ArrayList<>();  // out.get(u): {to, cost} for each edge leaving u

    public Graph(int n, int[][] edges) {
        this.n = n;
        for (int i = 0; i < n; i++) out.add(new ArrayList<>());
        for (int[] edge : edges) addEdge(edge);
    }

    public void addEdge(int[] edge) {
        out.get(edge[0]).add(new int[]{edge[1], edge[2]});
    }

    public int shortestPath(int node1, int node2) {
        final long INF = Long.MAX_VALUE / 4;
        long[] dist = new long[n];
        Arrays.fill(dist, INF);
        dist[node1] = 0;
        boolean[] settled = new boolean[n];
        for (int round = 0; round < n; round++) {
            int u = -1;
            for (int v = 0; v < n; v++) {
                if (!settled[v] && dist[v] < INF && (u == -1 || dist[v] < dist[u])) u = v;
            }
            if (u == -1) break;
            settled[u] = true;
            for (int[] e : out.get(u)) {
                if (dist[u] + e[1] < dist[e[0]]) dist[e[0]] = dist[u] + e[1];
            }
        }
        return dist[node2] < INF ? (int) dist[node2] : -1;
    }
}
