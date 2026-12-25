class Solution {
    public int countCompleteComponents(int n, int[][] edges) {
        int[] parent = new int[n];
        int[] groupSize = new int[n];
        for (int v = 0; v < n; v++) {
            parent[v] = v;
            groupSize[v] = 1;
        }
        for (int[] e : edges) {
            int ra = find(parent, e[0]);
            int rb = find(parent, e[1]);
            if (ra != rb) {
                if (groupSize[ra] < groupSize[rb]) {
                    int t = ra;
                    ra = rb;
                    rb = t;
                }
                parent[rb] = ra;
                groupSize[ra] += groupSize[rb];
            }
        }
        int[] linkCount = new int[n];
        for (int[] e : edges) {
            int root = find(parent, e[0]);
            linkCount[root]++;
        }
        int complete = 0;
        for (int v = 0; v < n; v++) {
            if (find(parent, v) == v) {
                long k = groupSize[v];
                long pairs = k * (k - 1) / 2;
                if (linkCount[v] == pairs) complete++;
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
