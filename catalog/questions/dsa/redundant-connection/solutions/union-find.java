class Solution {
    private int findRoot(int[] parent, int node) {
        while (parent[node] != node) {
            parent[node] = parent[parent[node]];  // halve the path as we go
            node = parent[node];
        }
        return node;
    }

    public int[] findRedundantConnection(int[][] edges) {
        int n = edges.length;
        int[] parent = new int[n + 1];
        for (int i = 0; i <= n; i++) {
            parent[i] = i;
        }
        for (int[] edge : edges) {
            int a = edge[0], b = edge[1];
            int rootA = findRoot(parent, a);
            int rootB = findRoot(parent, b);
            if (rootA == rootB) {
                return edge;
            }
            parent[rootA] = rootB;
        }
        return new int[0];
    }
}
