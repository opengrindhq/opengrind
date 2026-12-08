class Solution {
    public int numberOfWays(int n, int x) {
        final long MOD = 1_000_000_007L;
        long[] ways = new long[n + 1];
        ways[0] = 1;
        for (long base = 1; ; base++) {
            long power = 1;
            for (int k = 0; k < x; k++) power *= base;
            if (power > n) break;
            // Going down from the top total means each base is added at most once to any total.
            for (int total = n; total >= power; total--)
                ways[total] = (ways[total] + ways[(int) (total - power)]) % MOD;
        }
        return (int) ways[n];
    }
}
