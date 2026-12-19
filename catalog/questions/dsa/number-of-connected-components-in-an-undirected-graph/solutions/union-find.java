class Solution {
    private int[] parent;

    private int find(int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    public int countComponents(int n, int[][] edges) {
        parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;
        int groups = n;
        for (int[] e : edges) {
            int a = e[0], b = e[1];
            int ra = find(a), rb = find(b);
            if (ra != rb) {
                parent[ra] = rb;
                groups--;
            }
        }
        return groups;
    }
}
