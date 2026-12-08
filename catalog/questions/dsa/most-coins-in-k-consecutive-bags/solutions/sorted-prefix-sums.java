class Solution {
    public long maximumCoins(int[][] coins, int k) {
        int n = coins.length;
        long[][] segs = new long[n][];
        for (int i = 0; i < n; i++) segs[i] = new long[] {coins[i][0], coins[i][1], coins[i][2]};
        java.util.Arrays.sort(segs, (p, q) -> Long.compare(p[0], q[0]));
        long[] full = new long[n + 1];
        for (int i = 0; i < n; i++)
            full[i + 1] = full[i] + segs[i][2] * (segs[i][1] - segs[i][0] + 1);

        long[] starts = new long[2 * n + 1];
        starts[0] = 1;
        for (int i = 0; i < n; i++) {
            starts[2 * i + 1] = segs[i][0];
            starts[2 * i + 2] = Math.max(1L, segs[i][1] + 1 - k);
        }
        long best = 0;
        for (long s : starts) {
            best = Math.max(best, upTo(s + k - 1, segs, full) - upTo(s - 1, segs, full));
        }
        return best;
    }

    private static long upTo(long x, long[][] segs, long[] full) {
        int lo = 0, hi = segs.length - 1, j = -1;
        while (lo <= hi) {
            int mid = (lo + hi) / 2;
            if (segs[mid][0] <= x) {
                j = mid;
                lo = mid + 1;
            } else {
                hi = mid - 1;
            }
        }
        if (j < 0) return 0;
        return full[j] + segs[j][2] * (Math.min(x, segs[j][1]) - segs[j][0] + 1);
    }
}
