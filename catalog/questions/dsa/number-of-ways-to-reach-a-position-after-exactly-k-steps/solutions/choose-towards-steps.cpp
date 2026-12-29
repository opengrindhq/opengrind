#include <cstdlib>
using namespace std;

class Solution {
public:
    int numberOfWays(int startPos, int endPos, int k) {
        const long long MOD = 1000000007LL;
        int gap = abs(endPos - startPos);
        if (gap > k || (k - gap) % 2 != 0) return 0;
        // Steps towards the end: their count minus the steps away from the end equals the gap.
        int towards = (k + gap) / 2;
        long long num = 1, den = 1;
        for (int i = 0; i < towards; i++) {
            int slots = k - i;  // steps still free for this one
            num = num * slots % MOD;
            den = den * (i + 1) % MOD;
        }
        return (int)(num * power(den, MOD - 2, MOD) % MOD);
    }

private:
    long long power(long long base, long long exp, long long mod) {
        long long result = 1;
        base %= mod;
        while (exp > 0) {
            if (exp & 1) result = result * base % mod;
            base = base * base % mod;
            exp >>= 1;
        }
        return result;
    }
};
