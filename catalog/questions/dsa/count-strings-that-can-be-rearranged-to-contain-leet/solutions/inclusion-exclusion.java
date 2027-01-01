class Solution {
    private static final long MOD = 1000000007L;

    private long power(long base, long exponent) {
        long result = 1;
        base %= MOD;
        while (exponent > 0) {
            if ((exponent & 1) == 1) result = result * base % MOD;
            base = base * base % MOD;
            exponent >>= 1;
        }
        return result;
    }

    // Strings over `alphabet` letters, one of which is e, with at most one e.
    private long atMostOneE(long alphabet, long n) {
        long others = alphabet - 1;
        long noE = power(others, n);
        long rest = power(others, n - 1); // the places around a single e
        long oneE = n * rest % MOD;
        return (noE + oneE) % MOD;
    }

    public int stringCount(int n) {
        long total = power(26, n);
        long fewE = atMostOneE(26, n);
        long noLFewE = atMostOneE(25, n); // the same count as no t, few e
        long allThree = atMostOneE(24, n);
        long noL = power(25, n); // the same count as no t
        long noLNoT = power(24, n);
        // Take away the strings that break a rule, add the overlaps back, take away the triple.
        long singles = 2 * noL + fewE;
        long pairs = noLNoT + 2 * noLFewE;
        long triple = allThree;
        long bad = ((singles - pairs + triple) % MOD + MOD) % MOD;
        long good = (total - bad + MOD) % MOD;
        return (int) good;
    }
}
