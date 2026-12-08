class Solution {
    public long bestSpread(int n, int[][] edges, int[] price) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        int[] order = new int[n];
        boolean[] seen = new boolean[n];
        int size = 0;
        order[size++] = 0;
        seen[0] = true;
        for (int i = 0; i < size; i++) {
            int u = order[i];
            for (int v : adj.get(u)) {
                if (!seen[v]) {
                    seen[v] = true;
                    parent[v] = u;
                    order[size++] = v;
                }
            }
        }

        long[] down = new long[n];
        long[] top1 = new long[n];
        long[] top2 = new long[n];
        int[] top1Child = new int[n];
        Arrays.fill(top1Child, -1);
        for (int i = n - 1; i >= 0; i--) {
            int u = order[i];
            down[u] = price[u] + top1[u];
            int p = parent[u];
            if (p >= 0) {
                if (down[u] > top1[p]) {
                    top2[p] = top1[p];
                    top1[p] = down[u];
                    top1Child[p] = u;
                } else if (down[u] > top2[p]) {
                    top2[p] = down[u];
                }
            }
        }

        long[] up = new long[n];
        long best = 0;
        for (int i = 0; i < n; i++) {
            int u = order[i];
            for (int c : adj.get(u)) {
                if (c == parent[u]) continue;
                long other = top1Child[u] == c ? top2[u] : top1[u];
                up[c] = price[u] + Math.max(up[u], other);
                best = Math.max(best, Math.max(down[c], up[c]));
            }
        }
        return best;
    }
}
