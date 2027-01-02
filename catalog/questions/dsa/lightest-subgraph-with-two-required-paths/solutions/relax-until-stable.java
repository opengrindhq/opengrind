import java.util.Arrays;

class Solution {
    private static final long INF = 1L << 62;

    private static long[] settle(int n, int[][] edges, int start, boolean backwards) {
        long[] dist = new long[n];
        Arrays.fill(dist, INF);
        dist[start] = 0;
        boolean changed = true;
        while (changed) {
            changed = false;
            for (int[] e : edges) {
                int u = backwards ? e[1] : e[0];
                int v = backwards ? e[0] : e[1];
                if (dist[u] + e[2] < dist[v]) {
                    dist[v] = dist[u] + e[2];
                    changed = true;
                }
            }
        }
        return dist;
    }

    public long minimumWeight(int n, int[][] edges, int src1, int src2, int dest) {
        long[] fromSrc1 = settle(n, edges, src1, false);
        long[] fromSrc2 = settle(n, edges, src2, false);
        long[] toDest = settle(n, edges, dest, true);
        long best = INF;
        for (int v = 0; v < n; v++)
            if (fromSrc1[v] < INF && fromSrc2[v] < INF && toDest[v] < INF) {
                long total = fromSrc1[v] + fromSrc2[v] + toDest[v];
                best = Math.min(best, total);
            }
        return best < INF ? best : -1;
    }
}
