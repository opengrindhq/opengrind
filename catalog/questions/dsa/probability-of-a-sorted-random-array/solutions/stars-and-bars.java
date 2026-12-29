class Solution {
    private static final long MOD = 1000000007L;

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

    public int[] sortedChances(int[] nValues, int[] mValues) {
        int[] answers = new int[nValues.length];
        for (int t = 0; t < nValues.length; t++) {
            long n = nValues[t], m = mValues[t];
            // Sorted arrays of n values below m are rows of n stars and m - 1 bars: C(n + m - 1, n) of them.
            long ways = 1;
            for (long i = 1; i <= n; i++) {
                long places = m - 1 + i;  // where star i can go; each longer row is then made i times
                ways = ways * places % MOD * power(i, MOD - 2) % MOD;
            }
            long total = power(m, n);
            answers[t] = (int) (ways * power(total, MOD - 2) % MOD);
        }
        return answers;
    }
}
