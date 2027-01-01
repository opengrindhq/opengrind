class Solution {
    public int cheapestRouteCost(int[] start, int[] goal, int[][] shortcuts) {
        // Key points: the start, the goal, then the two ends of each shortcut in turn.
        int m = 2 + 2 * shortcuts.length;
        int[][] points = new int[m][];
        points[0] = start;
        points[1] = goal;
        for (int i = 0; i < shortcuts.length; i++) {
            int[] road = shortcuts[i];
            points[2 + 2 * i] = new int[] {road[0], road[1]};
            points[3 + 2 * i] = new int[] {road[2], road[3]};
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
            int x = points[u][0], y = points[u][1];
            long cost = best[u];
            for (int v = 0; v < m; v++) {
                best[v] = Math.min(best[v], cost + Math.abs(points[v][0] - x) + Math.abs(points[v][1] - y));
            }
            // Index 2, 4, 6 and so on is the start of a shortcut, and its end is the next index.
            if (u >= 2 && u % 2 == 0) {
                long ride = cost + shortcuts[(u - 2) / 2][4];
                best[u + 1] = Math.min(best[u + 1], ride);
            }
        }
        return (int) best[1];
    }
}
