class Solution {
    private int[] group;

    private int find(int x) {
        while (group[x] != x) {
            group[x] = group[group[x]];
            x = group[x];
        }
        return x;
    }

    public int[] findRedundantDirectedConnection(int[][] edges) {
        int n = edges.length;
        int[] parentOf = new int[n + 1];
        int[] first = null;
        int[] second = null;
        for (int[] e : edges) {
            int u = e[0], v = e[1];
            if (parentOf[v] != 0) {
                // v has two parent edges: the earlier one and this one.
                first = new int[] {parentOf[v], v};
                second = new int[] {u, v};
            } else {
                parentOf[v] = u;
            }
        }

        group = new int[n + 1];
        for (int i = 0; i <= n; i++) {
            group[i] = i;
        }
        for (int[] e : edges) {
            int u = e[0], v = e[1];
            boolean skipped = second != null && u == second[0] && v == second[1];
            if (skipped) {
                continue;
            }
            int rootU = find(u), rootV = find(v);
            if (rootU == rootV) {
                // A loop. If some node had two parents, the loop must go through the earlier of its two edges.
                return first != null ? first : e;
            }
            group[rootV] = rootU;
        }
        return second;
    }
}
