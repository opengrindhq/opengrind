class Solution {
    public boolean hasLongPath(int n, int[][] edges, int s, int k) {
        int[][] weight = new int[n][n];
        for (int[] row : weight) Arrays.fill(row, -1);
        for (int[] e : edges) {
            weight[e[0]][e[1]] = e[2];
            weight[e[1]][e[0]] = e[2];
        }
        int full = 1 << n;
        int[][] best = new int[full][n];
        for (int[] row : best) Arrays.fill(row, -1);
        best[1 << s][s] = 0;
        int longest = 0;
        for (int mask = 0; mask < full; mask++) {
            for (int v = 0; v < n; v++) {
                if (best[mask][v] < 0) continue;
                int here = best[mask][v];
                for (int u = 0; u < n; u++) {
                    if (weight[v][u] < 0 || ((mask >> u) & 1) == 1) continue;
                    int length = weight[v][u];
                    int nxt = mask | (1 << u);
                    int reached = here + length;
                    best[nxt][u] = Math.max(best[nxt][u], reached);
                    longest = Math.max(longest, reached);
                }
            }
        }
        return longest > k;
    }
}
