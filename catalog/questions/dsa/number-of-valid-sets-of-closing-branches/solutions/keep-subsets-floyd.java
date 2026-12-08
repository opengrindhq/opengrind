class Solution {
    public int numberOfSets(int n, int maxDistance, int[][] roads) {
        long INF = 1000000000000000000L;
        long[][] base = new long[n][n];
        for (long[] row : base) Arrays.fill(row, INF);
        for (int i = 0; i < n; i++) base[i][i] = 0;
        for (int[] r : roads) {
            int u = r[0], v = r[1];
            if (r[2] < base[u][v]) {
                base[u][v] = r[2];
                base[v][u] = r[2];
            }
        }
        int count = 0;
        for (int keep = 0; keep < (1 << n); keep++) {
            List<Integer> nodes = new ArrayList<>();
            for (int i = 0; i < n; i++)
                if (((keep >> i) & 1) == 1) nodes.add(i);
            long[][] dist = new long[n][];
            for (int i = 0; i < n; i++) dist[i] = base[i].clone();
            for (int k : nodes)
                for (int i : nodes)
                    for (int j : nodes)
                        if (dist[i][k] + dist[k][j] < dist[i][j]) dist[i][j] = dist[i][k] + dist[k][j];
            boolean ok = true;
            for (int i : nodes)
                for (int j : nodes)
                    if (dist[i][j] > maxDistance) ok = false;
            if (ok) count++;
        }
        return count;
    }
}
