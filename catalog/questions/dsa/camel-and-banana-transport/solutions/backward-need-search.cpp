#include <algorithm>
using namespace std;

class Solution {
public:
    int maxBananas(int bananas, int capacity, int distance) {
        auto reachable = [&](int count) {
            long long need = count;
            for (int step = 0; step < distance; step++) {
                if (need == 0) return true;
                long long trips = max(1LL, (need - 1 + capacity - 3) / (capacity - 2));
                need += 2 * trips - 1;
                if (need > bananas) return false;
            }
            return need <= bananas;
        };
        int low = 0, high = bananas;
        while (low < high) {
            int mid = (low + high + 1) / 2;
            if (reachable(mid)) {
                low = mid;
            } else {
                high = mid - 1;
            }
        }
        return low;
    }
};
