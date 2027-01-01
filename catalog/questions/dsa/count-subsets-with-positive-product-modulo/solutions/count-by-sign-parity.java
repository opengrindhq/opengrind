class Solution {
    public int countPositiveSubsets(int[] nums, int k) {
        final long MOD = 1000000007L;
        int n = nums.length;
        int pos = 0, neg = 0;
        for (int x : nums) {
            if (x > 0) pos++;
            else if (x < 0) neg++;
        }
        long[] fact = new long[n + 1];
        long[] inv = new long[n + 1];
        fact[0] = 1;
        for (int i = 1; i <= n; i++) fact[i] = fact[i - 1] * i % MOD;
        // inv[i] undoes multiplying by i!, so it stands in for dividing by i!.
        inv[n] = power(fact[n], MOD - 2, MOD);
        for (int i = n; i > 0; i--) inv[i - 1] = inv[i] * i % MOD;
        long total = 0;
        for (int j = 0; j <= Math.min(neg, k); j += 2) {
            int need = k - j;
            long negWays = comb(fact, inv, neg, j, MOD);
            long posWays = comb(fact, inv, pos, need, MOD);
            long ways = negWays * posWays % MOD;
            total = (total + ways) % MOD;
        }
        return (int) total;
    }

    private static long power(long b, long e, long mod) {
        long r = 1;
        b %= mod;
        while (e > 0) {
            if ((e & 1) == 1) r = r * b % mod;
            b = b * b % mod;
            e >>= 1;
        }
        return r;
    }

    private static long comb(long[] fact, long[] inv, int a, int b, long mod) {
        if (b < 0 || b > a) return 0;
        return fact[a] * inv[b] % mod * inv[a - b] % mod;
    }
}
