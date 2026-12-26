#include <vector>
using namespace std;

class Solution {
public:
    int superPow(int a, vector<int>& b) {
        const long long MOD = 1337;
        long long base = a % MOD;
        long long result = 1;  // a raised to the exponent read so far
        for (int digit : b) {
            // the exponent becomes 10 * exponent + digit: ten old results, and digit new copies of a
            long long tens = powMod(result, 10, MOD);
            long long extra = powMod(base, digit, MOD);
            result = tens * extra % MOD;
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
