#include <vector>
using namespace std;

class Solution {
public:
    static long long power(long long b, long long e, long long m) {
        long long r = 1;
        b %= m;
        while (e > 0) {
            if (e & 1) r = r * b % m;
            b = b * b % m;
            e >>= 1;
        }
        return r;
    }

    int countFactorizations(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        int total = 0;
        for (int a : nums) total += a;
        // The largest top number is an exponent plus a length, and neither is above total.
        int limit = 2 * total;
        vector<long long> fact(limit + 1, 1), invFact(limit + 1, 1);
        for (int i = 1; i <= limit; i++) fact[i] = fact[i - 1] * i % MOD;
        invFact[limit] = power(fact[limit], MOD - 2, MOD);
        for (int i = limit; i > 0; i--) invFact[i - 1] = invFact[i] * i % MOD;
        auto comb = [&](int n, int r) -> long long {
            if (r < 0 || r > n) return 0;
            return fact[n] * invFact[r] % MOD * invFact[n - r] % MOD;
        };
        vector<long long> ways(total + 1, 0);
        for (int m = 1; m <= total; m++) {
            long long w = 1;
            for (int a : nums) {
                // The copies and the dividers stand in a row: choose which spots hold the dividers.
                int dividers = m - 1;
                int spots = a + dividers;
                long long splits = comb(spots, dividers);
                w = w * splits % MOD;
            }
            ways[m] = w;
        }
        long long result = 0;
        for (int k = 1; k <= total; k++) {
            // Inclusion-exclusion: j of the k numbers are set to 1. exact ends as the sequences with no 1.
            long long exact = 0;
            for (int j = 0; j <= k; j++) {
                int free = k - j;
                long long pick = comb(k, j);
                long long term = pick * ways[free] % MOD;
                if (j % 2) exact = (exact - term + MOD) % MOD;
                else exact = (exact + term) % MOD;
            }
            result = (result + exact) % MOD;
        }
        return (int)result;
    }
};
