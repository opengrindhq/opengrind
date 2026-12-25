class Solution {
    public int longestPath(int vertices, int[][] edges, int source) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < vertices; i++) adj.add(new ArrayList<>());
        int[] indegree = new int[vertices];
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            indegree[e[1]]++;
        }
        Deque<Integer> queue = new ArrayDeque<>();
        for (int v = 0; v < vertices; v++)
            if (indegree[v] == 0) queue.add(v);
        List<Integer> order = new ArrayList<>();
        while (!queue.isEmpty()) {
            int v = queue.poll();
            order.add(v);
            for (int w : adj.get(v))
                if (--indegree[w] == 0) queue.add(w);
        }
        int[] dist = new int[vertices];
        Arrays.fill(dist, -1);
        dist[source] = 0;
        for (int v : order) {
            if (dist[v] < 0) continue;
            for (int w : adj.get(v)) {
                int candidate = dist[v] + 1;
                dist[w] = Math.max(dist[w], candidate);
            }
        }
        int best = 0;
        for (int d : dist) best = Math.max(best, d);
        return best;
    }
}
