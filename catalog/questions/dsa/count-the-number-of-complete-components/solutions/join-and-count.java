class Solution {
    public int countCompleteComponents(int n, int[][] edges) {
        int[] parent = new int[n];
        int[] compSize = new int[n];
        for (int v = 0; v < n; v++) {
            parent[v] = v;
            compSize[v] = 1;
        }
        for (int[] e : edges) {
            int ra = find(parent, e[0]);
            int rb = find(parent, e[1]);
            if (ra != rb) {
                if (compSize[ra] < compSize[rb]) {
                    int t = ra;
                    ra = rb;
                    rb = t;
                }
                parent[rb] = ra;
                compSize[ra] += compSize[rb];
            }
        }
        int[] edgeTotal = new int[n];
        for (int[] e : edges) edgeTotal[find(parent, e[0])]++;
        int complete = 0;
        for (int v = 0; v < n; v++) {
            if (find(parent, v) == v) {
                long k = compSize[v];
                if (edgeTotal[v] == k * (k - 1) / 2) complete++;
            }
        }
        return complete;
    }

    private int find(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
