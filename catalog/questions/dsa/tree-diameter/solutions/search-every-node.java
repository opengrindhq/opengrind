class Solution {
    public int treeDiameter(int n, int[][] edges) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int best = 0;
        for (int start = 0; start < n; start++) {
            int[] dist = new int[n];
            Arrays.fill(dist, -1);
            dist[start] = 0;
            Deque<Integer> queue = new ArrayDeque<>();
            queue.add(start);
            int far = start;
            while (!queue.isEmpty()) {
                int node = queue.poll();
                far = node; // the queue gives the nearest first, so the last one out is a farthest node
                for (int nxt : adj.get(node)) {
                    if (dist[nxt] < 0) {
                        dist[nxt] = dist[node] + 1;
                        queue.add(nxt);
                    }
                }
            }
            int reach = dist[far];
            best = Math.max(best, reach);
        }
        return best;
    }
}
