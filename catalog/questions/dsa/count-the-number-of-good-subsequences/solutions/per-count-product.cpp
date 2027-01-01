#include <algorithm>
#include <string>
#include <vector>
using namespace std;

static long long modPow(long long b, long long e, long long mod) {
    long long r = 1;
    b %= mod;
    while (e > 0) {
        if (e & 1) r = r * b % mod;
        b = b * b % mod;
        e >>= 1;
    }
    return r;
}

class Solution {
public:
    int countGoodSubsequences(string s) {
        const long long MOD = 1000000007LL;
        int n = s.size();
        vector<int> counts(26, 0);
        for (char ch : s) counts[ch - 'a']++;
        int m = 0;
        for (int c : counts) m = max(m, c);
        vector<long long> fact(n + 1, 1), inv(n + 1, 1), prod(m + 1, 1);
        for (int i = 1; i <= n; i++) fact[i] = fact[i - 1] * i % MOD;
        inv[n] = modPow(fact[n], MOD - 2, MOD);
        for (int i = n; i > 0; i--) inv[i - 1] = inv[i] * i % MOD;
        for (int c : counts)
            for (int f = 1; f <= c; f++) {
                long long binom = fact[c] * inv[f] % MOD * inv[c - f] % MOD;
                long long ways = 1 + binom;
                prod[f] = prod[f] * ways % MOD;
            }
        long long total = 0;
        for (int f = 1; f <= m; f++) {
            long long good = prod[f] - 1;
            total = (total + good + MOD) % MOD;
        }
        return (int)total;
    }
};
