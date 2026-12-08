#include <vector>
using namespace std;

class Solution {
public:
    long long product(long long a, long long b) {
        const long long MOD = 1000000007LL;
        if (b == 0) return 0;
        long long rest = product(a * 2 % MOD, b >> 1);
        return (b & 1) ? (rest + a) % MOD : rest;
    }

    int multiplyMod(int m, int n) {
        return (int)product(m % 1000000007LL, n);
    }
};
