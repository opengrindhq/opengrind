class Solution {
    public int numberOfWays(int n, int x) {
        final long MOD = 1_000_000_007L;
        long total = count(n, 1, x);
        return (int) (total % MOD);
    }

    private long count(long remaining, long base, int x) {
        long power = 1;
        for (int k = 0; k < x; k++) power *= base;
        if (remaining == 0) return 1;
        if (power > remaining) return 0;
        long ways = 0;
        // Take this number's power, or take 0: leave the number out. Nothing is remembered between branches.
        for (long taken : new long[] {power, 0})
            ways += count(remaining - taken, base + 1, x);
        return ways;
    }
}
