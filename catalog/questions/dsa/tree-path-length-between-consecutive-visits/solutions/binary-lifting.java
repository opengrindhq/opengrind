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

        // up[j][v] is the node 2^j steps above v. A jump that would pass the root stays on it.
        int levels = 1;
        while ((1 << levels) < n) levels++;
        int[][] up = new int[levels][n];
        up[0] = parent;
        for (int j = 1; j < levels; j++) {
            for (int v = 0; v < n; v++) {
                int mid = up[j - 1][v];  // halfway there
                up[j][v] = up[j - 1][mid];
            }
        }

        long total = 0;
        int cur = 0;
        for (int b : battles) {
            int meet = lca(up, depth, cur, b);
            int leg = depth[cur] + depth[b] - 2 * depth[meet];
            total += leg;
            cur = b;
        }
        return total;
    }

    private int lca(int[][] up, int[] depth, int x, int y) {
        if (depth[x] < depth[y]) {
            int t = x;
            x = y;
            y = t;
        }
        // Lift the deeper node by the gap between the depths, one binary digit at a time.
        int gap = depth[x] - depth[y];
        for (int k = 0, rest = gap; rest > 0; k++, rest >>= 1) {
            int digit = rest & 1;
            if (digit == 1) x = up[k][x];
        }
        if (x == y) return x;
        // Climb together, longest jump first, but never onto a shared node.
        for (int size = up.length - 1; size >= 0; size--) {
            int upX = up[size][x], upY = up[size][y];
            if (upX != upY) {
                x = upX;
                y = upY;
            }
        }
        int above = up[0][x];  // both now stand right under it
        return above;
    }
}
