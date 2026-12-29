class Solution {
    public int numberOfSets(int n, int maxDistance, int[][] roads) {
        long INF = 1000000000000000000L;
        long[][] base = roadTable(n, roads, INF);
        int count = 0;
        for (int keep = 0; keep < (1 << n); keep++) {
            // Bit i of keep is set when branch i stays open.
            List<Integer> nodes = new ArrayList<>();
            for (int i = 0; i < n; i++)
                if (((keep >> i) & 1) == 1) nodes.add(i);
            long[][] dist = new long[n][];
            for (int i = 0; i < n; i++) dist[i] = base[i].clone();
            // Let each open branch in turn be a stop, and keep any shorter way it gives.
            for (int k : nodes)
                for (int i : nodes)
                    for (int j : nodes)
                        if (dist[i][k] + dist[k][j] < dist[i][j]) {
                            long through = dist[i][k] + dist[k][j];
                            dist[i][j] = through;
                        }
            long farthest = 0;
            for (int i : nodes)
                for (int j : nodes) farthest = Math.max(farthest, dist[i][j]);
            if (farthest <= maxDistance) count++;
        }
        return count;
    }

    // The shortest road between each pair, both ways: 0 to itself, INF where no road joins them.
    private long[][] roadTable(int n, int[][] roads, long INF) {
        long[][] base = new long[n][n];
        for (long[] row : base) Arrays.fill(row, INF);
        for (int i = 0; i < n; i++) base[i][i] = 0;
        for (int[] r : roads) {
            int u = r[0], v = r[1], w = r[2];
            if (w < base[u][v]) {
                base[u][v] = w;
                base[v][u] = w;
            }
        }
        return base;
    }
}
