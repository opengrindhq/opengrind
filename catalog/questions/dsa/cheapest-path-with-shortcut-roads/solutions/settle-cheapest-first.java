class Solution {
    public int cheapestRouteCost(int[] start, int[] goal, int[][] shortcuts) {
        int m = 2 + 2 * shortcuts.length;
        int[] xs = new int[m];
        int[] ys = new int[m];
        xs[0] = start[0];
        ys[0] = start[1];
        xs[1] = goal[0];
        ys[1] = goal[1];
        for (int i = 0; i < shortcuts.length; i++) {
            xs[2 + 2 * i] = shortcuts[i][0];
            ys[2 + 2 * i] = shortcuts[i][1];
            xs[3 + 2 * i] = shortcuts[i][2];
            ys[3 + 2 * i] = shortcuts[i][3];
        }
        long INF = Long.MAX_VALUE / 4;
        long[] best = new long[m];
        Arrays.fill(best, INF);
        best[0] = 0;
        boolean[] settled = new boolean[m];
        for (int step = 0; step < m; step++) {
            int u = -1;
            for (int v = 0; v < m; v++) {
                if (!settled[v] && (u == -1 || best[v] < best[u])) u = v;
            }
            settled[u] = true;
            for (int v = 0; v < m; v++) {
                long walk = best[u] + Math.abs(xs[v] - xs[u]) + Math.abs(ys[v] - ys[u]);
                best[v] = Math.min(best[v], walk);
            }
            if (u >= 2 && u % 2 == 0) {
                best[u + 1] = Math.min(best[u + 1], best[u] + shortcuts[(u - 2) / 2][4]);
            }
        }
        return (int) best[1];
    }
}
