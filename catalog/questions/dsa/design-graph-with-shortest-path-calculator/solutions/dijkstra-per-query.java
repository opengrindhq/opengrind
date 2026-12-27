class Graph {
    private final int n;
    private final List<List<int[]>> out = new ArrayList<>();  // out.get(u): {end, cost} for each edge leaving u

    public Graph(int n, int[][] edges) {
        this.n = n;
        for (int i = 0; i < n; i++) out.add(new ArrayList<>());
        for (int[] edge : edges) addEdge(edge);
    }

    public void addEdge(int[] edge) {
        int start = edge[0], end = edge[1], cost = edge[2];
        out.get(start).add(new int[]{end, cost});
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
                int v = e[0], cost = e[1];
                long through = dist[u] + cost;  // the cost of reaching v by way of u
                if (through < dist[v]) dist[v] = through;
            }
        }
        return dist[node2] < INF ? (int) dist[node2] : -1;
    }
}
