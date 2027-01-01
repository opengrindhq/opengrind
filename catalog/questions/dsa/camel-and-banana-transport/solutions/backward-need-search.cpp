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
        int low = 0, high = bananas;
        while (low < high) {
            int mid = (low + high + 1) / 2;
            long long need = bananasNeeded(mid);
            if (need <= bananas) {
                low = mid; // mid can arrive, so fewer is never the most
            } else {
                high = mid - 1; // mid needs too many, so more does too
            }
        }
        return low;
    }
};
