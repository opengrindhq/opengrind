class Solution {
    public int makeConnected(int n, int[][] connections) {
        if (connections.length < n - 1) return -1;
        int[] parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;
        int pieces = n;
        for (int[] edge : connections) {
            int ra = edge[0];
            while (parent[ra] != ra) {
                parent[ra] = parent[parent[ra]];
                ra = parent[ra];
            }
            int rb = edge[1];
            while (parent[rb] != rb) {
                parent[rb] = parent[parent[rb]];
                rb = parent[rb];
            }
            if (ra != rb) {
                // Only a cable that joins two pieces lowers the count; a loop-closing cable is spare.
                parent[ra] = rb;
                pieces--;
            }
        }
        return pieces - 1;
    }
}
