class Solution {
    private static final long INF = 1000000000000000000L;
    private int LIMIT;
    // Box 1 covers heights 0 to LIMIT. Boxes 2 * node and 2 * node + 1 cover its two halves.
    // Each box keeps one line, slope * x + icept.
    private long[] slope;
    private long[] icept;

    private void addLine(long m, long c) {
        int node = 1, lo = 0, hi = LIMIT;
        while (true) {
            int mid = (lo + hi) / 2;
            long held = slope[node] * mid + icept[node];
            long fresh = m * mid + c;
            if (fresh < held) {
                long tm = slope[node];
                slope[node] = m;
                m = tm;
                long tc = icept[node];
                icept[node] = c;
                c = tc;
            }
            // m, c is now the line that lost at mid. It can still win on one side only.
            if (lo == hi) return;
            boolean winsLeft = m * lo + c < slope[node] * lo + icept[node];
            boolean winsRight = m * hi + c < slope[node] * hi + icept[node];
            if (winsLeft) {
                node = 2 * node;
                hi = mid;
            } else if (winsRight) {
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
        LIMIT = 0;  // the greatest height: nobody asks above it
        for (int value : a) LIMIT = Math.max(LIMIT, value);
        slope = new long[4 * (LIMIT + 1)];
        icept = new long[4 * (LIMIT + 1)];
        int n = a.length;
        long[] best = new long[n];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int jump = 1; jump <= k; jump++) {
            Arrays.fill(slope, 0);
            Arrays.fill(icept, INF);
            long[] nxt = best.clone();
            for (int j = 0; j < n; j++) {
                long height = a[j];
                if (j > 0) {
                    long lowest = lowestAt(height);
                    if (lowest < INF) {
                        long cost = lowest + height * height + b[j];
                        nxt[j] = Math.min(nxt[j], cost);
                    }
                }
                if (best[j] < INF) addLine(-2 * height, best[j] + height * height);
            }
            best = nxt;
        }
        return best[n - 1];
    }
}
