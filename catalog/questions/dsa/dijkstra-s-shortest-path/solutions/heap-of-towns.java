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
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> Integer.compare(a[0], b[0]));
        heap.add(new int[]{0, source});
        while (!heap.isEmpty()) {
            int[] top = heap.poll();
            int d = top[0], u = top[1];
            // An older entry for this town is still in the heap; a shorter one was already handled.
            if (d > dist[u]) continue;
            for (int[] edge : graph.get(u)) {
                int v = edge[0], w = edge[1];
                int arrival = d + w;
                if (arrival < dist[v]) {
                    dist[v] = arrival;
                    heap.add(new int[]{arrival, v});
                }
            }
        }
        return dist;
    }
}
