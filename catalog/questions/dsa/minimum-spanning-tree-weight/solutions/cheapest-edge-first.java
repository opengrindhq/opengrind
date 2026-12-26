class Solution {
    public int mstWeight(int n, int[][] edges) {
        int[] parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;
        int[][] byWeight = edges.clone();
        Arrays.sort(byWeight, (a, b) -> a[2] - b[2]);
        int total = 0;
        for (int[] edge : byWeight) {
            int u = edge[0], v = edge[1], w = edge[2];
            int rootU = find(parent, u), rootV = find(parent, v);
            if (rootU != rootV) {
                parent[rootU] = rootV;
                total += w;
            }
        }
        return total;
    }

    private int find(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
