#include <algorithm>
using namespace std;

class Solution {
public:
    long long maxCoinValue(long long coin) {
        return best(coin);
    }

private:
    long long best(long long v) {
        if (v < 2) return v;  // a coin of 0 or 1 only exchanges for coins worth 0
        long long exchanged = 0;
        for (int part = 2; part <= 4; part++) {
            exchanged += best(v / part);
        }
        long long result = max(v, exchanged);
        return result;
    }
};
