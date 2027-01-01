class Solution {
    public int countGoodSubsequences(String s) {
        final long MOD = 1000000007L;
        int n = s.length();
        int[] counts = new int[26];
        for (int i = 0; i < n; i++) counts[s.charAt(i) - 'a']++;
        int m = 0;
        for (int c : counts) m = Math.max(m, c);
        long[] fact = new long[n + 1];
        long[] inv = new long[n + 1];
        long[] prod = new long[m + 1];
        fact[0] = 1;
        for (int i = 1; i <= n; i++) fact[i] = fact[i - 1] * i % MOD;
        inv[n] = modPow(fact[n], MOD - 2, MOD);
        for (int i = n; i > 0; i--) inv[i - 1] = inv[i] * i % MOD;
        Arrays.fill(prod, 1L);
        for (int c : counts)
            for (int f = 1; f <= c; f++) {
                long binom = fact[c] * inv[f] % MOD * inv[c - f] % MOD;
                long ways = 1 + binom;
                prod[f] = prod[f] * ways % MOD;
            }
        long total = 0;
        for (int f = 1; f <= m; f++) {
            long good = prod[f] - 1;
            total = (total + good + MOD) % MOD;
        }
        return (int) total;
    }

    private static long modPow(long b, long e, long mod) {
        long r = 1;
        b %= mod;
        while (e > 0) {
            if ((e & 1) == 1) r = r * b % mod;
            b = b * b % mod;
            e >>= 1;
        }
        return r;
    }
}
