#include <algorithm>
using namespace std;

class Solution {
public:
    int binomialMod(int n, int r, int p) {
        long long mod = p;
        int k = min(r, n - r);
        long long top = 1, bottom = 1;
        for (int i = 1; i <= k; i++) {
            long long factor = n - k + i;
            long long product = top * factor;
            top = product % mod;
            bottom = bottom * i % mod;
        }
        // mod is prime, so bottom^(mod-2) undoes a multiplication by bottom.
        long long inv = 1, base = bottom;
        long long copies = mod - 2;
        long long e = copies;
        while (e > 0) {
            if (e % 2 == 1) {
                long long joined = inv * base;
                inv = joined % mod;
            }
            long long square = base * base;
            base = square % mod;
            e /= 2;
        }
        long long undone = top * inv;
        return (int)(undone % mod);
    }
};
