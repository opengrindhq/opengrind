#include <algorithm>
#include <cstdlib>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    long long minTotalDistance(int n, vector<int>& gates, vector<int>& fishermen) {
        vector<int> order = {0, 1, 2};
        long long best = -1;
        do {
            vector<int> free(n);
            iota(free.begin(), free.end(), 1);
            vector<vector<int>> taken(3);
            for (int i : order) {
                int g = gates[i];
                int hi = lower_bound(free.begin(), free.end(), g) - free.begin();
                int lo = hi - 1;
                for (int person = 0; person < fishermen[i]; person++) {
                    // The nearer of the two wins. A tie, or nothing left above, goes to the lower spot.
                    if (lo >= 0 && (hi >= (int)free.size() || g - free[lo] <= free[hi] - g)) lo--;
                    else hi++;
                }
                // The group filled one unbroken stretch of the free list.
                taken[i].assign(free.begin() + lo + 1, free.begin() + hi);
                free.erase(free.begin() + lo + 1, free.begin() + hi);
            }
            long long total = 0;
            for (int i = 0; i < 3; i++) {
                for (int spot : taken[i]) total += abs(spot - gates[i]);
            }
            if (best < 0 || total < best) best = total;
        } while (next_permutation(order.begin(), order.end()));
        return best;
    }
};
