class Solution {
    public int countAtLeastFixed(long n, long k) {
        final long MOD = 1000000007L;
        long[] derangements = {1, 0, 1, 2, 9};
        long total = 0;
        for (long m = 0; m <= n - k; m++) {
            long falling = 1, fact = 1;
            for (long i = 0; i < m; i++) {
                falling = falling * ((n - i) % MOD) % MOD;
                fact *= i + 1;
            }
            long choose = falling * modPow(fact % MOD, MOD - 2, MOD) % MOD;
            total = (total + choose * derangements[(int) m]) % MOD;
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
