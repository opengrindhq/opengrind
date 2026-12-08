#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minTotalDistance(int n, vector<int>& gates, vector<int>& fishermen) {
        vector<int> order = {0, 1, 2};
        long long best = -1;
        do {
            vector<int> freeSpots(n);
            for (int i = 0; i < n; i++) freeSpots[i] = i + 1;
            long long total = 0;
            for (int idx : order) {
                int g = gates[idx], k = fishermen[idx];
                int hi = lower_bound(freeSpots.begin(), freeSpots.end(), g) - freeSpots.begin();
                int lo = hi - 1;
                for (int s = 0; s < k; s++) {
                    if (lo >= 0 && (hi >= (int)freeSpots.size() || g - freeSpots[lo] <= freeSpots[hi] - g)) {
                        total += g - freeSpots[lo];
                        lo--;
                    } else {
                        total += freeSpots[hi] - g;
                        hi++;
                    }
                }
                freeSpots.erase(freeSpots.begin() + lo + 1, freeSpots.begin() + hi);
            }
            if (best < 0 || total < best) best = total;
        } while (next_permutation(order.begin(), order.end()));
        return best;
    }
};
