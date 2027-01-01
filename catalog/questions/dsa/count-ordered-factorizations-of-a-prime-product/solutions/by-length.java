class Solution {
    public int countFactorizations(int[] nums) {
        final long MOD = 1000000007L;
        int total = 0;
        for (int a : nums) total += a;
        // The largest top number is an exponent plus a length, and neither is above total.
        int limit = 2 * total;
        long[] fact = new long[limit + 1];
        long[] invFact = new long[limit + 1];
        fact[0] = 1;
        for (int i = 1; i <= limit; i++) fact[i] = fact[i - 1] * i % MOD;
        invFact[limit] = power(fact[limit], MOD - 2, MOD);
        for (int i = limit; i > 0; i--) invFact[i - 1] = invFact[i] * i % MOD;
        long[] ways = new long[total + 1];
        for (int m = 1; m <= total; m++) {
            long w = 1;
            for (int a : nums) {
                // The copies and the dividers stand in a row: choose which spots hold the dividers.
                int dividers = m - 1;
                int spots = a + dividers;
                long splits = comb(fact, invFact, spots, dividers, MOD);
                w = w * splits % MOD;
            }
            ways[m] = w;
        }
        long result = 0;
        for (int k = 1; k <= total; k++) {
            // Inclusion-exclusion: j of the k numbers are set to 1. exact ends as the sequences with no 1.
            long exact = 0;
            for (int j = 0; j <= k; j++) {
                int free = k - j;
                long pick = comb(fact, invFact, k, j, MOD);
                long term = pick * ways[free] % MOD;
                if (j % 2 == 1) exact = (exact - term + MOD) % MOD;
                else exact = (exact + term) % MOD;
            }
            result = (result + exact) % MOD;
        }
        return (int) result;
    }

    private static long comb(long[] fact, long[] invFact, int n, int r, long mod) {
        if (r < 0 || r > n) return 0;
        return fact[n] * invFact[r] % mod * invFact[n - r] % mod;
    }

    private static long power(long b, long e, long m) {
        long r = 1;
        b %= m;
        while (e > 0) {
            if ((e & 1) == 1) r = r * b % m;
            b = b * b % m;
            e >>= 1;
        }
        return r;
    }
}
