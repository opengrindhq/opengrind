class Solution {
    public int countComponents(int n, int[][] edges) {
        int[] parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;
        int groups = n;
        for (int[] e : edges) {
            int ra = e[0], rb = e[1];
            while (parent[ra] != ra) {
                parent[ra] = parent[parent[ra]];
                ra = parent[ra];
            }
            while (parent[rb] != rb) {
                parent[rb] = parent[parent[rb]];
                rb = parent[rb];
            }
            if (ra != rb) {
                parent[ra] = rb;
                groups--;
            }
        }
        return groups;
    }
}
