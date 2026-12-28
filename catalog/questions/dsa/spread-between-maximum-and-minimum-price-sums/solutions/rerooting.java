class Solution {
    public long bestSpread(int n, int[][] edges, int[] price) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }

        // Walk the tree from node 0 with a list, so no recursion is needed. Parents come before children.
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        boolean[] seen = new boolean[n];
        seen[0] = true;
        int[] order = new int[n];
        int size = 0;
        order[size++] = 0;
        for (int i = 0; i < size; i++) {
            int node = order[i];
            for (int near : adj.get(node)) {
                if (!seen[near]) {
                    seen[near] = true;
                    parent[near] = node;
                    order[size++] = near;
                }
            }
        }

        // down[v]: the best path that starts at v and stays in its subtree, v's price included.
        // top1[v] and top2[v]: the two best downs among v's children. 0 means there is none.
        long[] down = new long[n];
        long[] top1 = new long[n];
        long[] top2 = new long[n];
        int[] top1Child = new int[n];
        Arrays.fill(top1Child, -1);
        for (int i = n - 1; i >= 0; i--) {
            int v = order[i];
            down[v] = price[v] + top1[v];
            int p = parent[v];
            if (p >= 0) {
                if (down[v] > top1[p]) {
                    top2[p] = top1[p];
                    top1[p] = down[v];
                    top1Child[p] = v;
                } else if (down[v] > top2[p]) {
                    top2[p] = down[v];
                }
            }
        }

        // up[c]: the best path that starts at c's parent u and never enters c's subtree.
        long[] up = new long[n];
        long best = 0;
        for (int i = 0; i < n; i++) {
            int u = order[i];
            for (int c : adj.get(u)) {
                if (c == parent[u]) continue;
                long other = top1Child[u] == c ? top2[u] : top1[u];
                long longer = Math.max(up[u], other);
                up[c] = price[u] + longer;
                best = Math.max(best, Math.max(down[c], up[c]));
            }
        }
        return best;
    }
}
