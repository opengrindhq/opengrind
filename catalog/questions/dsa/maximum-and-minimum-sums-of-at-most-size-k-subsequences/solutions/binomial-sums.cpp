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
            for (int i = 1; i <= n; i++) fact[i] = fact[i - 1] * i % MOD;
            inv[n] = powMod(fact[n], MOD - 2);
            for (int i = n; i >= 1; i--) inv[i - 1] = inv[i] * i % MOD;
            auto choose = [&](int m) -> long long {
                if (m < r) return 0;
                return fact[m] * inv[r] % MOD * inv[m - r] % MOD;
            };
            ways[0] = 1;
            for (int m = 1; m <= n; m++) {
                ways[m] = ((2 * ways[m - 1] - choose(m - 1)) % MOD + MOD) % MOD;
            }
        }

        long long running = 0;
        for (int m = 0; m < n; m++) {
            running = (running + ways[m]) % MOD;
            prefix[m] = running;
        }
        auto before = [&](int x) -> long long { return x >= 0 ? prefix[x] : 0; };

        long long total = 0;
        for (int i = 0; i < n; i++) {
            total = (total + 2 * a[i] % MOD + a[i] * before(n - 2 - i) % MOD + a[i] * before(i - 1) % MOD) % MOD;
        }
        return (int)total;
    }
};
