class Solution {
    public long totalTravel(int n, int[][] edges, int[] battles) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }

        // Walk out from the root once, noting each node's parent and depth.
        int[] parent = new int[n];
        int[] depth = new int[n];
        boolean[] seen = new boolean[n];
        seen[0] = true;
        int[] order = new int[n];
        int found = 1;
        for (int i = 0; i < found; i++) {
            int node = order[i];
            for (int near : adj.get(node)) {
                if (!seen[near]) {
                    seen[near] = true;
                    parent[near] = node;
                    depth[near] = depth[node] + 1;
                    order[found++] = near;
                }
            }
        }

        long total = 0;
        int cur = 0;
        for (int b : battles) {
            int x = cur, y = b;
            int leg = 0;
            while (depth[x] > depth[y]) {
                x = parent[x];
                leg++;
            }
            while (depth[y] > depth[x]) {
                y = parent[y];
                leg++;
            }
            while (x != y) {
                x = parent[x];
                y = parent[y];
                leg += 2;
            }
            total += leg;
            cur = b;
        }
        return total;
    }
}
