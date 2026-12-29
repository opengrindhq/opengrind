class Solution {
    public long countGcdPairs(int low, int high, int g) {
        int lo = (low + g - 1) / g;  // low / g, rounded up
        int hi = high / g;
        if (lo > hi) return 0;
        // exact[d] counts the pairs (a, b) in [lo, hi] whose gcd is exactly d.
        long[] exact = new long[hi + 1];
        for (int d = hi; d >= 1; d--) {
            long count = hi / d - (lo - 1) / d;  // multiples of d in [lo, hi]
            long shared = count * count;
            long bigger = 0;
            for (int k = 2 * d; k <= hi; k += d) bigger += exact[k];
            exact[d] = shared - bigger;
        }
        return exact[1];
    }
}
