class Solution {
    private static final long MOD = 1_000_000_007L;

    private static long power(long base, long exp) {
        long result = 1;
        base %= MOD;
        while (exp > 0) {
            if ((exp & 1) == 1) result = result * base % MOD;
            base = base * base % MOD;
            exp >>= 1;
        }
        return result;
    }

    // C(top, e) modulo MOD, for a small e.
    private static long choose(long top, int e) {
        long num = 1, den = 1;
        for (int i = 1; i <= e; i++) {
            num = num * ((top - e + i) % MOD) % MOD;
            den = den * i % MOD;
        }
        return num * power(den, MOD - 2) % MOD;
    }

    public int[] waysToFillArray(int[][] queries) {
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            long n = queries[q][0];
            int rest = queries[q][1];
            long ways = 1;
            for (int p = 2; p * p <= rest; p++) {
                int e = 0;
                while (rest % p == 0) {
                    rest /= p;
                    e++;
                }
                if (e > 0) ways = ways * choose(n + e - 1, e) % MOD;
            }
            if (rest > 1) ways = ways * n % MOD;
            answers[q] = (int) ways;
        }
        return answers;
    }
}
