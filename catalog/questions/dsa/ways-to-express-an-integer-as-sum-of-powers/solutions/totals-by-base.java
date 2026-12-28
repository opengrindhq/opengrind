class Solution {
    public int numberOfWays(int n, int x) {
        final long MOD = 1_000_000_007L;
        long[] ways = new long[n + 1];
        ways[0] = 1; // the empty set makes 0
        for (long base = 1; ; base++) {
            long power = 1;
            for (int k = 0; k < x; k++) power *= base;
            if (power > n) break;
            // Going down from the top total means each base is added at most once to any total.
            for (int total = n; total >= power; total--) {
                int rest = (int) (total - power);
                long skip = ways[total]; // the sets without this base
                long take = ways[rest];  // the sets with it
                ways[total] = (skip + take) % MOD;
            }
        }
        return (int) ways[n];
    }
}
