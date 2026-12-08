class Solution {
    public int minClosedWalk(int n, int[][] roads) {
        long INF = 1000000000000000000L;
        long[][] d = new long[n][n];
        for (int i = 0; i < n; i++) {
            Arrays.fill(d[i], INF);
            d[i][i] = 0;
        }
        int[] deg = new int[n];
        long total = 0;
        for (int[] r : roads) {
            int a = r[0] - 1, b = r[1] - 1;
            d[a][b] = Math.min(d[a][b], r[2]);
            d[b][a] = d[a][b];
            deg[a]++;
            deg[b]++;
            total += r[2];
        }
        for (int k = 0; k < n; k++)
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    d[i][j] = Math.min(d[i][j], d[i][k] + d[k][j]);
        for (int i = 0; i < n; i++)
            if (d[0][i] >= INF) return -1;
        List<Integer> odd = new ArrayList<>();
        for (int i = 0; i < n; i++)
            if (deg[i] % 2 == 1) odd.add(i);
        int k = odd.size();
        if (k == 0) return (int) total;
        long[] best = new long[1 << k];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int mask = 1; mask < (1 << k); mask++) {
            if (Integer.bitCount(mask) % 2 == 1) continue;
            int i = Integer.numberOfTrailingZeros(mask);
            int rest = mask ^ (1 << i);
            for (int j = i + 1; j < k; j++) {
                if (((rest >> j) & 1) == 1)
                    best[mask] = Math.min(best[mask], best[rest ^ (1 << j)] + d[odd.get(i)][odd.get(j)]);
            }
        }
        return (int) (total + best[(1 << k) - 1]);
    }
}
