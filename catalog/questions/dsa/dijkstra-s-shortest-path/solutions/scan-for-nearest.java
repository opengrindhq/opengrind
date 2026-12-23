class Solution {
    public int[] shortestDistances(int vertexCount, int[][] edges, int source) {
        final int INF = 1000000000;
        List<List<int[]>> graph = new ArrayList<>();
        for (int i = 0; i < vertexCount; i++) {
            graph.add(new ArrayList<>());
        }
        for (int[] e : edges) {
            graph.get(e[0]).add(new int[]{e[1], e[2]});
            graph.get(e[1]).add(new int[]{e[0], e[2]});
        }
        int[] dist = new int[vertexCount];
        Arrays.fill(dist, INF);
        dist[source] = 0;
        boolean[] done = new boolean[vertexCount];
        for (int round = 0; round < vertexCount; round++) {
            // Pick the nearest town not yet finished. Scanning every town each step is the slow part.
            int u = -1;
            for (int x = 0; x < vertexCount; x++) {
                if (!done[x] && dist[x] < INF && (u == -1 || dist[x] < dist[u])) u = x;
            }
            if (u == -1) break;
            done[u] = true;
            for (int[] edge : graph.get(u)) {
                int v = edge[0], w = edge[1];
                int arrival = dist[u] + w;
                if (arrival < dist[v]) dist[v] = arrival;
            }
        }
        return dist;
    }
}
