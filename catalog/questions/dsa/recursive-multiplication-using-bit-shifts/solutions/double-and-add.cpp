#include <vector>
using namespace std;

class Solution {
    static constexpr long long MOD = 1000000007LL;

    // What `count` copies of `copy` add up to.
    long long addUp(long long copy, long long count) {
        if (count == 0) return 0;
        long long spare = (count & 1) ? copy : 0; // an odd count leaves one copy with no partner
        long long doubled = (copy << 1) % MOD; // what every pair is worth
        long long pairs = count >> 1;
        long long rest = addUp(doubled, pairs);
        long long total = (rest + spare) % MOD;
        return total;
    }

public:
    int multiplyMod(int m, int n) {
        return (int)addUp(m % MOD, n);
    }
};
