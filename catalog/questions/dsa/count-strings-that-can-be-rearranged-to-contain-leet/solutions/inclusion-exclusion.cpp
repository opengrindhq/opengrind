#include <vector>
using namespace std;

class Solution {
public:
    int stringCount(int n) {
        const long long MOD = 1000000007LL;
        auto power = [&](long long base, long long e) {
            long long result = 1;
            base %= MOD;
            while (e > 0) {
                if (e & 1) result = result * base % MOD;
                base = base * base % MOD;
                e >>= 1;
            }
            return result;
        };
        auto atMostOneE = [&](long long alphabet) {
            long long others = alphabet - 1;
            return (power(others, n) + (long long)n * power(others, n - 1)) % MOD;
        };
        long long total = power(26, n);
        long long singles = (2 * power(25, n) + atMostOneE(26)) % MOD;
        long long pairs = (atMostOneE(25) + power(24, n) + atMostOneE(25)) % MOD;
        long long triple = atMostOneE(24);
        long long bad = ((singles - pairs + triple) % MOD + MOD) % MOD;
        return (int)(((total - bad) % MOD + MOD) % MOD);
    }
};
