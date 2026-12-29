#include <vector>
using namespace std;

class Solution {
public:
    long long countGcdPairs(int low, int high, int g) {
        int lo = (low + g - 1) / g;  // low / g, rounded up
        int hi = high / g;
        if (lo > hi) return 0;
        // exact[d] counts the pairs (a, b) in [lo, hi] whose gcd is exactly d.
        vector<long long> exact(hi + 1, 0);
        for (int d = hi; d >= 1; d--) {
            long long count = hi / d - (lo - 1) / d;  // multiples of d in [lo, hi]
            long long shared = count * count;
            long long bigger = 0;
            for (int k = 2 * d; k <= hi; k += d) bigger += exact[k];
            exact[d] = shared - bigger;
        }
        return exact[1];
    }
};
