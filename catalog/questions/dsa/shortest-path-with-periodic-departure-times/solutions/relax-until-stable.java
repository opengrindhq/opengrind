class Solution {
    public long earliestArrival(int n, int[][] edges, int[] periods, int src, int des) {
        long inf = 1L << 62;
        long[] best = new long[n];
        Arrays.fill(best, inf);
        best[src] = 0;
        boolean changed = true;
        while (changed) {
            changed = false;
            for (int[] e : edges) {
                int u = e[0], v = e[1], w = e[2];
                for (int side = 0; side < 2; side++) {
                    int a = side == 0 ? u : v;
                    int b = side == 0 ? v : u;
                    if (best[a] == inf) continue;
                    long p = periods[a];
                    long leave = (best[a] + p - 1) / p * p;
                    long arrive = leave + w;
                    if (arrive < best[b]) {
                        best[b] = arrive;
                        changed = true;
                    }
                }
            }
        }
        return best[des] < inf ? best[des] : -1;
    }
}
