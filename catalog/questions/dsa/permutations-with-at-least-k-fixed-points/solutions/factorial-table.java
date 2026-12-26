class Solution {
    public int countAtLeastFixed(long n, long k) {
        final long MOD = 1000000007L;
        // derangements[m]: the orders of m unfixed positions that leave none of them fixed.
        long[] derangements = {1, 0, 1, 2, 9};
        long[] fact = new long[(int) (n + 1)];
        fact[0] = 1;
        for (int i = 1; i <= n; i++) {
            fact[i] = fact[i - 1] * i % MOD;
        }
        long most = n - k;  // at least k fixed means at most this many unfixed
        long total = 0;
        for (int m = 0; m <= most; m++) {
            int fixed = (int) (n - m);
            long choose = fact[(int) n] * modPow(fact[m] * fact[fixed] % MOD, MOD - 2, MOD) % MOD;
            long orders = derangements[m];
            long term = choose * orders;
            total = (total + term) % MOD;
        }
        return (int) total;
    }

    private static long modPow(long base, long exp, long mod) {
        long result = 1;
        base %= mod;
        while (exp > 0) {
            if ((exp & 1) == 1) result = result * base % mod;
            base = base * base % mod;
            exp >>= 1;
        }
        return result;
    }
}
