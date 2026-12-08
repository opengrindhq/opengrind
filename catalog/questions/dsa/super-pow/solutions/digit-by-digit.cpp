#include <vector>
using namespace std;

class Solution {
public:
    int superPow(int a, vector<int>& b) {
        const long long MOD = 1337;
        long long base = a % MOD;
        long long result = 1;
        for (int digit : b) {
            result = powMod(result, 10, MOD) * powMod(base, digit, MOD) % MOD;
        }
        return (int)result;
    }

private:
    long long powMod(long long x, long long e, long long m) {
        long long r = 1;
        x %= m;
        while (e > 0) {
            if (e & 1) r = r * x % m;
            x = x * x % m;
            e >>= 1;
        }
        return r;
    }
};
