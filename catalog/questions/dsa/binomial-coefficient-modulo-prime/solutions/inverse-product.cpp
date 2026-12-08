#include <algorithm>
using namespace std;

class Solution {
public:
    int binomialMod(int n, int r, int p) {
        long long mod = p;
        int k = min(r, n - r);
        long long top = 1, bottom = 1;
        for (int i = 1; i <= k; i++) {
            top = top * (n - k + i) % mod;
            bottom = bottom * i % mod;
        }
        // mod is prime, so bottom^(mod-2) is the inverse of bottom.
        long long inv = 1, base = bottom, e = mod - 2;
        while (e > 0) {
            if (e & 1) inv = inv * base % mod;
            base = base * base % mod;
            e >>= 1;
        }
        return (int)(top * inv % mod);
    }
};
