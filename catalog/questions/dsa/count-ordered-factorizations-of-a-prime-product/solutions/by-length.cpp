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
        const int LIMIT = 1000;
        int total = 0;
        for (int a : nums) total += a;
        vector<long long> fact(LIMIT + 1, 1), invFact(LIMIT + 1, 1);
        for (int i = 1; i <= LIMIT; i++) fact[i] = fact[i - 1] * i % MOD;
        invFact[LIMIT] = power(fact[LIMIT], MOD - 2, MOD);
        for (int i = LIMIT; i > 0; i--) invFact[i - 1] = invFact[i] * i % MOD;
        auto comb = [&](int n, int r) -> long long {
            if (r < 0 || r > n) return 0;
            return fact[n] * invFact[r] % MOD * invFact[n - r] % MOD;
        };
        vector<long long> ways(total + 1, 0);
        for (int m = 1; m <= total; m++) {
            long long w = 1;
            for (int a : nums) w = w * comb(a + m - 1, m - 1) % MOD;
            ways[m] = w;
        }
        long long result = 0;
        for (int k = 1; k <= total; k++) {
            for (int j = 0; j <= k; j++) {
                long long term = comb(k, j) * ways[k - j] % MOD;
                if (j % 2) result = (result - term + MOD) % MOD;
                else result = (result + term) % MOD;
            }
        }
        return (int)result;
    }
};
