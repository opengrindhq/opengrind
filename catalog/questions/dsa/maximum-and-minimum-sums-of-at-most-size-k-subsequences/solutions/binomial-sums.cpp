#include <algorithm>
#include <vector>
using namespace std;

const long long MOD = 1000000007LL;

long long powMod(long long b, long long e) {
    long long result = 1;
    b %= MOD;
    while (e > 0) {
        if (e & 1) result = result * b % MOD;
        b = b * b % MOD;
        e >>= 1;
    }
    return result;
}

class Solution {
public:
    int minMaxSums(vector<int>& nums, int k) {
        vector<long long> a(nums.begin(), nums.end());
        sort(a.begin(), a.end());
        int n = (int)a.size();
        int r = k - 2;

        vector<long long> ways(n + 1, 0), prefix(n + 1, 0);
        if (r >= 0) {
            vector<long long> fact(n + 1, 1), inv(n + 1, 1);
            for (int j = 1; j <= n; j++) fact[j] = fact[j - 1] * j % MOD;
            inv[n] = powMod(fact[n], MOD - 2);
            for (int j = n; j >= 1; j--) inv[j - 1] = inv[j] * j % MOD;
            auto choose = [&](int m) -> long long {
                if (m < r) return 0;
                return fact[m] * inv[r] % MOD * inv[m - r] % MOD;
            };
            ways[0] = 1;
            for (int m = 1; m <= n - 2; m++) {
                // Each old pick leaves the new element out or takes it, but a pick of r is full.
                long long old = ways[m - 1];
                long long full = choose(m - 1);
                ways[m] = ((2 * old - full) % MOD + MOD) % MOD;
            }
        }

        long long running = 0;
        for (int m = 0; m < n - 1; m++) {
            running = (running + ways[m]) % MOD;
            prefix[m] = running;
        }
        auto before = [&](int x) -> long long { return x >= 0 ? prefix[x] : 0; };

        long long total = 0;
        for (int i = 0; i < n; i++) {
            long long value = a[i];
            long long asSmallest = before(n - 2 - i);
            long long asLargest = before(i - 1);
            // Alone, it is both the smallest and the largest, so it counts twice.
            long long added = value * ((2 + asSmallest + asLargest) % MOD) % MOD;
            total = (total + added) % MOD;
        }
        return (int)total;
    }
};
