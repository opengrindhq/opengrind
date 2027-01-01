#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countPositiveSubsets(vector<int>& nums, int k) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        int pos = 0, neg = 0;
        for (int x : nums) {
            if (x > 0) pos++;
            else if (x < 0) neg++;
        }
        vector<long long> fact(n + 1, 1), inv(n + 1, 1);
        for (int i = 1; i <= n; i++) fact[i] = fact[i - 1] * i % MOD;
        auto power = [&](long long b, long long e) {
            long long r = 1;
            b %= MOD;
            while (e > 0) {
                if (e & 1) r = r * b % MOD;
                b = b * b % MOD;
                e >>= 1;
            }
            return r;
        };
        // inv[i] undoes multiplying by i!, so it stands in for dividing by i!.
        inv[n] = power(fact[n], MOD - 2);
        for (int i = n; i > 0; i--) inv[i - 1] = inv[i] * i % MOD;
        auto comb = [&](int a, int b) -> long long {
            if (b < 0 || b > a) return 0;
            return fact[a] * inv[b] % MOD * inv[a - b] % MOD;
        };
        long long total = 0;
        for (int j = 0; j <= min(neg, k); j += 2) {
            int need = k - j;
            long long negWays = comb(neg, j);
            long long posWays = comb(pos, need);
            long long ways = negWays * posWays % MOD;
            total = (total + ways) % MOD;
        }
        return (int)total;
    }
};
