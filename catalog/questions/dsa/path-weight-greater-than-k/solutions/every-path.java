class Solution {
    private int n, k;
    private int[][] weight;
    private boolean[] onPath;

    public boolean hasLongPath(int n, int[][] edges, int s, int k) {
        this.n = n;
        this.k = k;
        weight = new int[n][n];
        for (int[] row : weight) Arrays.fill(row, -1);
        for (int[] e : edges) {
            weight[e[0]][e[1]] = e[2];
            weight[e[1]][e[0]] = e[2];
        }
        onPath = new boolean[n];
        return walk(s, 0);
    }

    // The path stands at v and is `total` long. A vertex is marked while the path uses it, then freed.
    private boolean walk(int v, int total) {
        if (total > k) return true;
        onPath[v] = true;
        for (int u = 0; u < n; u++) {
            if (weight[v][u] < 0 || onPath[u]) continue;
            int length = weight[v][u];
            if (walk(u, total + length)) return true;
        }
        onPath[v] = false;
        return false;
    }
}
