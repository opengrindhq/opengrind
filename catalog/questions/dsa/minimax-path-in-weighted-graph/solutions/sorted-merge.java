class Solution {
    public int minMaxPath(int n, int[][] edges, int source, int target) {
        int[] parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;
        int[][] ordered = edges.clone();
        Arrays.sort(ordered, (p, q) -> Integer.compare(p[2], q[2]));
        for (int[] e : ordered) {
            int a = e[0], b = e[1], w = e[2];
            int rootA = root(parent, a), rootB = root(parent, b);
            if (rootA != rootB) parent[rootA] = rootB;
            int rootSource = root(parent, source), rootTarget = root(parent, target);
            if (rootSource == rootTarget) return w;
        }
        return -1;
    }

    private static int root(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
