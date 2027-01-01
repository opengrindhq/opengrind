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

    // C(spots, e) modulo MOD, for a small e.
    private static long choose(long spots, int e) {
        long num = 1, den = 1;
        for (int i = 1; i <= e; i++) {
            num = num * ((spots - e + i) % MOD) % MOD;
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
                long shares = 1;
                if (e > 0) {
                    // A line of e copies and n - 1 dividers: choose which spots hold the copies.
                    long spots = n + e - 1;
                    shares = choose(spots, e);
                }
                ways = ways * shares % MOD;
            }
            // What is left is one prime to the first power: n ways to pick its slot.
            if (rest > 1) ways = ways * n % MOD;
            answers[q] = (int) ways;
        }
        return answers;
    }
}
