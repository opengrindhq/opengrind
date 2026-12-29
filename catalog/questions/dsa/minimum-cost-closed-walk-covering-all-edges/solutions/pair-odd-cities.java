class Solution {
    public int minClosedWalk(int n, int[][] roads) {
        final long INF = 1000000000000000000L;
        long[][] dist = new long[n][n];
        for (int i = 0; i < n; i++) {
            Arrays.fill(dist[i], INF);
            dist[i][i] = 0;
        }
        int[] count = new int[n]; // roads at each city
        long total = 0;
        for (int[] road : roads) {
            int a = road[0] - 1, b = road[1] - 1, t = road[2];
            dist[a][b] = dist[b][a] = Math.min(dist[a][b], t);
            count[a]++;
            count[b]++;
            total += t;
        }

        // Cheapest routes: let each city take a turn as a stop on the way.
        for (int mid = 0; mid < n; mid++)
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    dist[i][j] = Math.min(dist[i][j], dist[i][mid] + dist[mid][j]);
        for (int i = 0; i < n; i++)
            if (dist[0][i] >= INF) return -1;

        List<Integer> odd = new ArrayList<>();
        for (int i = 0; i < n; i++)
            if (count[i] % 2 == 1) odd.add(i);
        int k = odd.size();
        // best[group] is the least extra time that pairs up the odd cities whose bits are set in group.
        long[] best = new long[1 << k];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int group = 1; group < (1 << k); group++) {
            if (Integer.bitCount(group) % 2 == 1) continue;
            int p = Integer.numberOfTrailingZeros(group); // the lowest city in the group
            int first = odd.get(p);
            for (int q = p + 1; q < k; q++) {
                if (((group >> q) & 1) == 1) {
                    int partner = odd.get(q);
                    int others = group ^ (1 << p) ^ (1 << q);
                    long cost = dist[first][partner] + best[others];
                    best[group] = Math.min(best[group], cost);
                }
            }
        }
        long extra = best[(1 << k) - 1];
        return (int) (total + extra);
    }
}
