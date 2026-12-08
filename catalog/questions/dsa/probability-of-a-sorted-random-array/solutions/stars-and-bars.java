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
            long ways = 1;
            for (long i = 1; i <= n; i++) {
                ways = ways * ((m - 1 + i) % MOD) % MOD * power(i, MOD - 2) % MOD;
            }
            long total = power(m, n);
            answers[t] = (int) (ways * power(total, MOD - 2) % MOD);
        }
        return answers;
    }
}
