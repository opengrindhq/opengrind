class Solution {
    public int distanceSum(int m, int n, int k) {
        final long mod = 1_000_000_007L;
        long rows = m, columns = n;
        long pairTotal = 0;
        for (long rowGap = 1; rowGap < rows; rowGap++) {
            long rowPairs = rows - rowGap; // pairs of rows this far apart
            long cellPairs = rowPairs * columns * columns; // any column at each end
            long adds = rowGap * cellPairs;
            pairTotal += adds;
        }
        for (long columnGap = 1; columnGap < columns; columnGap++) {
            long columnPairs = columns - columnGap; // pairs of columns this far apart
            long cellPairs = columnPairs * rows * rows; // any row at each end
            long adds = columnGap * cellPairs;
            pairTotal += adds;
        }

        // Two pieces sit on a pair of cells. The rest go on the free cells: C(free, rest) ways.
        long free = rows * columns - 2, rest = k - 2;
        long top = 1, bottom = 1;
        for (long i = 0; i < rest; i++) {
            top = top * (free - i) % mod;
            bottom = bottom * (i + 1) % mod;
        }
        long ways = top * power(bottom, mod - 2, mod) % mod;
        return (int) (pairTotal % mod * ways % mod);
    }

    private long power(long base, long exponent, long mod) {
        long result = 1;
        while (exponent > 0) {
            if ((exponent & 1) == 1) result = result * base % mod;
            base = base * base % mod;
            exponent >>= 1;
        }
        return result;
    }
}
