class Solution {
    public int countWithinK(int n, int[][] edges, int k, int[] marked) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int[] worst = new int[n];
        for (int source : marked) {
            int[] dist = distances(adj, n, source);
            for (int v = 0; v < n; v++) {
                worst[v] = Math.max(worst[v], dist[v]);
            }
        }
        int count = 0;
        for (int v = 0; v < n; v++) {
            if (worst[v] < k) count++;
        }
        return count;
    }

    private int[] distances(List<List<Integer>> adj, int n, int source) {
        int[] dist = new int[n];
        Arrays.fill(dist, -1);
        dist[source] = 0;
        Deque<Integer> queue = new ArrayDeque<>();
        queue.add(source);
        while (!queue.isEmpty()) {
            int node = queue.poll();
            for (int nxt : adj.get(node)) {
                if (dist[nxt] < 0) {
                    dist[nxt] = dist[node] + 1;
                    queue.add(nxt);
                }
            }
        }
        return dist;
    }
}
