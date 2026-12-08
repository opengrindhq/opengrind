#include <vector>
using namespace std;

class Solution {
public:
    long long countGcdPairs(int low, int high, int g) {
        int lo = (low + g - 1) / g;
        int hi = high / g;
        if (lo > hi) return 0;
        vector<long long> exact(hi + 1, 0);
        for (int d = hi; d >= 1; d--) {
            long long count = hi / d - (lo - 1) / d;
            long long pairs = count * count;
            for (int k = 2 * d; k <= hi; k += d) pairs -= exact[k];
            exact[d] = pairs;
        }
        return exact[1];
    }
};
