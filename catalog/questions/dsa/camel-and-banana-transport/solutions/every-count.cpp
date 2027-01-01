#include <algorithm>
using namespace std;

class Solution {
public:
    int maxBananas(int bananas, int capacity, int distance) {
        // Bananas needed at the start so that count arrive, or the first need above the stock.
        auto bananasNeeded = [&](int count) {
            long long need = count;
            for (int step = 0; step < distance; step++) {
                // A trip that comes back drops capacity - 2, and the last drops capacity - 1. Round up.
                long long trips = max(1LL, (need - 1 + capacity - 3) / (capacity - 2));
                long long eaten = 2 * trips - 1; // trips forward and trips - 1 back, one banana each
                need += eaten;
                if (need > bananas) break;
            }
            return need;
        };
        int best = 0;
        while (best < bananas) {
            int count = best + 1;
            long long need = bananasNeeded(count);
            if (need > bananas) {
                break;
            }
            best = count;
        }
        return best;
    }
};
