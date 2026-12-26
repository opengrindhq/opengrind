class Solution {
    public int treeDiameter(int n, int[][] edges) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int end = farthest(adj, 0)[0];
        int[] last = farthest(adj, end);
        int far = last[0], diameter = last[1]; // a longest path runs from end to far
        return diameter;
    }

    // Breadth-first search from start: the farthest node reached, and its distance.
    private int[] farthest(List<List<Integer>> adj, int start) {
        int n = adj.size();
        int[] dist = new int[n];
        Arrays.fill(dist, -1);
        dist[start] = 0;
        Deque<Integer> queue = new ArrayDeque<>();
        queue.add(start);
        int far = start;
        while (!queue.isEmpty()) {
            int node = queue.poll();
            if (dist[node] > dist[far]) far = node;
            for (int nxt : adj.get(node)) {
                if (dist[nxt] < 0) {
                    dist[nxt] = dist[node] + 1;
                    queue.add(nxt);
                }
            }
        }
        return new int[]{far, dist[far]};
    }
}
