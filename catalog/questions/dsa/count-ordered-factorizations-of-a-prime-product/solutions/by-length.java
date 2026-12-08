class Solution {
    public int countFactorizations(int[] nums) {
        final long MOD = 1000000007L;
        final int LIMIT = 1000;
        int total = 0;
        for (int a : nums) total += a;
        long[] fact = new long[LIMIT + 1];
        long[] invFact = new long[LIMIT + 1];
        fact[0] = 1;
        for (int i = 1; i <= LIMIT; i++) fact[i] = fact[i - 1] * i % MOD;
        invFact[LIMIT] = power(fact[LIMIT], MOD - 2, MOD);
        for (int i = LIMIT; i > 0; i--) invFact[i - 1] = invFact[i] * i % MOD;
        long[] ways = new long[total + 1];
        for (int m = 1; m <= total; m++) {
            long w = 1;
            for (int a : nums) w = w * comb(fact, invFact, a + m - 1, m - 1, MOD) % MOD;
            ways[m] = w;
        }
        long result = 0;
        for (int k = 1; k <= total; k++) {
            for (int j = 0; j <= k; j++) {
                long term = comb(fact, invFact, k, j, MOD) * ways[k - j] % MOD;
                if (j % 2 == 1) result = (result - term + MOD) % MOD;
                else result = (result + term) % MOD;
            }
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
