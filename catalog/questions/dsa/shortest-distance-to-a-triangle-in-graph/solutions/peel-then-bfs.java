class Solution {
    public int[] triangleDistances(int n, int[][] edges) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        int[] deg = new int[n];
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
            deg[e[0]]++;
            deg[e[1]]++;
        }
        // A leaf has one neighbour, so it can't be on the triangle. Removing it may make a new leaf.
        boolean[] removed = new boolean[n];
        Deque<Integer> leaves = new ArrayDeque<>();
        for (int i = 0; i < n; i++)
            if (deg[i] == 1) leaves.push(i);
        while (!leaves.isEmpty()) {
            int leaf = leaves.pop();
            removed[leaf] = true;
            for (int neighbour : adj.get(leaf)) {
                if (!removed[neighbour]) {
                    deg[neighbour]--;
                    if (deg[neighbour] == 1) leaves.push(neighbour);
                }
            }
        }
        // A node that never had an edge is still here too, so ask for two neighbours.
        List<Integer> triangle = new ArrayList<>();
        for (int i = 0; i < n; i++)
            if (!removed[i] && deg[i] >= 2) triangle.add(i);
        int[] dist = new int[n];
        Arrays.fill(dist, -1);
        for (int i : triangle) dist[i] = 0;
        Deque<Integer> queue = new ArrayDeque<>(triangle);
        while (!queue.isEmpty()) {
            int node = queue.poll();
            for (int near : adj.get(node)) {
                if (dist[near] == -1) {
                    dist[near] = dist[node] + 1;
                    queue.add(near);
                }
            }
        }
        return dist;
    }
}
