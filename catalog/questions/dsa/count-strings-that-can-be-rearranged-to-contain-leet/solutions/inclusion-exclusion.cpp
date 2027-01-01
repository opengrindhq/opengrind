class Solution {
    static constexpr long long MOD = 1000000007LL;

    long long power(long long base, long long exponent) {
        long long result = 1;
        base %= MOD;
        while (exponent > 0) {
            if (exponent & 1) result = result * base % MOD;
            base = base * base % MOD;
            exponent >>= 1;
        }
        return result;
    }

    // Strings over `alphabet` letters, one of which is e, with at most one e.
    long long atMostOneE(long long alphabet, long long n) {
        long long others = alphabet - 1;
        long long noE = power(others, n);
        long long rest = power(others, n - 1);  // the places around a single e
        long long oneE = n * rest % MOD;
        return (noE + oneE) % MOD;
    }

public:
    int stringCount(int n) {
        long long total = power(26, n);
        long long fewE = atMostOneE(26, n);
        long long noLFewE = atMostOneE(25, n);  // the same count as no t, few e
        long long allThree = atMostOneE(24, n);
        long long noL = power(25, n);  // the same count as no t
        long long noLNoT = power(24, n);
        // Take away the strings that break a rule, add the overlaps back, take away the triple.
        long long singles = 2 * noL + fewE;
        long long pairs = noLNoT + 2 * noLFewE;
        long long triple = allThree;
        long long bad = ((singles - pairs + triple) % MOD + MOD) % MOD;
        long long good = (total - bad + MOD) % MOD;
        return (int)good;
    }
};
