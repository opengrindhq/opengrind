class Solution {
    public long countGcdPairs(int low, int high, int g) {
        int lo = (low + g - 1) / g;
        int hi = high / g;
        if (lo > hi) return 0;
        long[] exact = new long[hi + 1];
        for (int d = hi; d >= 1; d--) {
            long count = hi / d - (lo - 1) / d;
            long pairs = count * count;
            for (int k = 2 * d; k <= hi; k += d) pairs -= exact[k];
            exact[d] = pairs;
        }
        return exact[1];
    }
}
