class Solution {
    public long minimumCost(String source, String target, String[] original, String[] changed, int[] cost) {
        final long INF = Long.MAX_VALUE / 4;
        // Number every rule text.
        Map<String, Integer> ids = new HashMap<>();
        for (String text : original) ids.putIfAbsent(text, ids.size());
        for (String text : changed) ids.putIfAbsent(text, ids.size());
        int m = ids.size();

        // dist[a][b] is the cheapest chain of rules that turns text a into text b.
        long[][] dist = new long[m][m];
        for (long[] row : dist) Arrays.fill(row, INF);
        for (int a = 0; a < m; a++) dist[a][a] = 0;
        for (int r = 0; r < original.length; r++) {
            int a = ids.get(original[r]), b = ids.get(changed[r]);
            dist[a][b] = Math.min(dist[a][b], cost[r]);
        }
        for (int k = 0; k < m; k++)
            for (int i = 0; i < m; i++)
                if (dist[i][k] < INF)
                    for (int j = 0; j < m; j++)
                        dist[i][j] = Math.min(dist[i][j], dist[i][k] + dist[k][j]);

        // best[p] is the least cost to put the first p letters right.
        int n = source.length();
        TreeSet<Integer> lengths = new TreeSet<>();
        for (String text : original) lengths.add(text.length());
        long[] best = new long[n + 1];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int start = 0; start < n; start++) {
            if (best[start] >= INF) continue;
            if (source.charAt(start) == target.charAt(start)) best[start + 1] = Math.min(best[start + 1], best[start]);
            for (int length : lengths) {
                int stop = start + length;
                if (stop > n) break;
                Integer have = ids.get(source.substring(start, stop)), want = ids.get(target.substring(start, stop));
                if (have == null || want == null) continue;
                long chain = dist[have][want];
                if (chain < INF) best[stop] = Math.min(best[stop], best[start] + chain);
            }
        }
        return best[n] >= INF ? -1 : best[n];
    }
}
