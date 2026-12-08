class Solution {
    private static final int LIMIT = 10000;
    private static final long INF = 1000000000000000000L;
    private final long[] slope = new long[4 * (LIMIT + 1)];
    private final long[] icept = new long[4 * (LIMIT + 1)];

    private void addLine(long m, long c) {
        int node = 1, lo = 0, hi = LIMIT;
        while (true) {
            int mid = (lo + hi) / 2;
            if (m * mid + c < slope[node] * mid + icept[node]) {
                long tm = slope[node];
                slope[node] = m;
                m = tm;
                long tc = icept[node];
                icept[node] = c;
                c = tc;
            }
            if (lo == hi) return;
            if (m * lo + c < slope[node] * lo + icept[node]) {
                node = 2 * node;
                hi = mid;
            } else if (m * hi + c < slope[node] * hi + icept[node]) {
                node = 2 * node + 1;
                lo = mid + 1;
            } else {
                return;
            }
        }
    }

    private long lowestAt(long x) {
        int node = 1, lo = 0, hi = LIMIT;
        long res = INF;
        while (true) {
            res = Math.min(res, slope[node] * x + icept[node]);
            if (lo == hi) return res;
            int mid = (lo + hi) / 2;
            if (x <= mid) {
                node = 2 * node;
                hi = mid;
            } else {
                node = 2 * node + 1;
                lo = mid + 1;
            }
        }
    }

    public long minJumpCost(int[] a, int[] b, int k) {
        int n = a.length;
        long[] best = new long[n];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int t = 0; t < k; t++) {
            Arrays.fill(slope, 0);
            Arrays.fill(icept, INF);
            long[] nxt = best.clone();
            for (int j = 0; j < n; j++) {
                long aj = a[j];
                if (j > 0) {
                    long q = lowestAt(aj);
                    if (q < INF) nxt[j] = Math.min(nxt[j], q + aj * aj + b[j]);
                }
                if (best[j] < INF) addLine(-2 * aj, best[j] + aj * aj);
            }
            best = nxt;
        }
        return best[n - 1];
    }
}
