class Solution {
    private static final long MOD = 1000000007L;

    private long power(long base, long e) {
        long result = 1;
        base %= MOD;
        while (e > 0) {
            if ((e & 1) == 1) result = result * base % MOD;
            base = base * base % MOD;
            e >>= 1;
        }
        return result;
    }

    private long atMostOneE(long alphabet, int n) {
        long others = alphabet - 1;
        return (power(others, n) + (long) n * power(others, n - 1)) % MOD;
    }

    public int stringCount(int n) {
        long total = power(26, n);
        long singles = (2 * power(25, n) + atMostOneE(26, n)) % MOD;
        long pairs = (atMostOneE(25, n) + power(24, n) + atMostOneE(25, n)) % MOD;
        long triple = atMostOneE(24, n);
        long bad = ((singles - pairs + triple) % MOD + MOD) % MOD;
        return (int) (((total - bad) % MOD + MOD) % MOD);
    }
}
