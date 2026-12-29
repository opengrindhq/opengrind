class Solution {
    public long maximumCoins(int[][] coins, int k) {
        int n = coins.length;
        int[][] stretches = coins.clone();
        java.util.Arrays.sort(stretches, (p, q) -> Integer.compare(p[0], q[0]));
        long[] full = new long[n + 1]; // full[j]: all the coins in the first j stretches
        long[] lefts = new long[2 * n + 1];
        lefts[0] = 1;
        for (int i = 0; i < n; i++) {
            long start = stretches[i][0], end = stretches[i][1], count = stretches[i][2];
            long held = count * (end - start + 1);
            full[i + 1] = full[i] + held;
            long ending = Math.max(1, end - k + 1);
            lefts[2 * i + 1] = start;
            lefts[2 * i + 2] = ending;
        }

        long best = 0;
        for (long left : lefts) {
            long right = left + k - 1;
            long through = coinsUpTo(right, stretches, full);
            long before = coinsUpTo(left - 1, stretches, full);
            long total = through - before;
            best = Math.max(best, total);
        }
        return best;
    }

    private static long coinsUpTo(long bag, int[][] stretches, long[] full) {
        int lo = 0, hi = stretches.length - 1, j = -1; // j: the last stretch that starts by this bag
        while (lo <= hi) {
            int mid = (lo + hi) / 2;
            if (stretches[mid][0] <= bag) {
                j = mid;
                lo = mid + 1;
            } else {
                hi = mid - 1;
            }
        }
        if (j < 0) return 0;
        long first = stretches[j][0], last = stretches[j][1], each = stretches[j][2];
        return full[j] + each * (Math.min(bag, last) - first + 1);
    }
}
