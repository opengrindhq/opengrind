class Solution {
    private int find(int[] group, int x) {
        while (group[x] != x) x = group[x];
        return x;
    }

    public int maxKDivisibleComponents(int n, int[][] edges, int[] values, int k) {
        int m = edges.length;
        int best = 0;
        // Try every set of edges to cut. Bit i of `cut` says whether edge i is removed.
        // Far too slow long before the bits of a 64-bit number run out.
        long last = 1L << Math.min(m, 62);
        for (long cut = 0; cut < last; cut++) {
            // Join the two ends of every edge that stays.
            int[] group = new int[n];
            for (int v = 0; v < n; v++) group[v] = v;
            for (int i = 0; i < m; i++) {
                boolean removed = i < 62 && ((cut >> i) & 1) == 1;
                if (!removed) group[find(group, edges[i][0])] = find(group, edges[i][1]);
            }
            long[] totals = new long[n];
            for (int v = 0; v < n; v++) totals[find(group, v)] += values[v];
            int pieces = 0;
            boolean good = true;
            for (int v = 0; v < n; v++) {
                if (group[v] == v) {
                    pieces++;
                    if (totals[v] % k != 0) good = false;
                }
            }
            if (good) best = Math.max(best, pieces);
        }
        return best;
    }
}
