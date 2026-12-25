class Solution {
    public int countWithinK(int n, int[][] edges, int k, int[] marked) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int[] d0 = distances(adj, n, marked[0]);
        int a = marked[0];
        for (int m : marked) {
            if (d0[m] > d0[a]) a = m;
        }
        int[] da = distances(adj, n, a);
        int b = a;
        for (int m : marked) {
            if (da[m] > da[b]) b = m;
        }
        int[] db = distances(adj, n, b);
        int count = 0;
        for (int v = 0; v < n; v++) {
            int worst = Math.max(da[v], db[v]); // how far v's farthest marked node is
            if (worst < k) count++;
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
