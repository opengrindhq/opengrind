class Solution {
    public List<Integer> findMinHeightTrees(int n, int[][] edges) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int v = 0; v < n; v++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }

        int[] heights = new int[n];
        int best = n;
        for (int root = 0; root < n; root++) {
            // Walk outward from this root, so nodes join `order` from nearest to farthest.
            int[] depth = new int[n];
            Arrays.fill(depth, -1);
            depth[root] = 0;
            List<Integer> order = new ArrayList<>();
            order.add(root);
            for (int i = 0; i < order.size(); i++) {
                int node = order.get(i);
                for (int neighbour : adj.get(node)) {
                    if (depth[neighbour] == -1) {
                        depth[neighbour] = depth[node] + 1;
                        order.add(neighbour);
                    }
                }
            }
            int far = order.get(order.size() - 1);
            int height = depth[far];
            heights[root] = height;
            best = Math.min(best, height);
        }

        List<Integer> roots = new ArrayList<>();
        for (int root = 0; root < n; root++) {
            if (heights[root] == best) roots.add(root);
        }
        return roots;
    }
}
