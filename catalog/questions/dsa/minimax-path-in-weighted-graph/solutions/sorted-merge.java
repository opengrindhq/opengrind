class Solution {
    public int minMaxPath(int n, int[][] edges, int source, int target) {
        int[] parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;
        int[][] sorted = edges.clone();
        Arrays.sort(sorted, (p, q) -> Integer.compare(p[2], q[2]));
        for (int[] e : sorted) {
            int ra = root(parent, e[0]);
            int rb = root(parent, e[1]);
            if (ra != rb) parent[ra] = rb;
            if (root(parent, source) == root(parent, target)) return e[2];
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
