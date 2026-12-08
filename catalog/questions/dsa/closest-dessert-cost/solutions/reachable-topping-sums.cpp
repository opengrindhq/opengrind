#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int closestCost(vector<int>& baseCosts, vector<int>& toppingCosts, int target) {
        // The closest single base is d away from target. A topping total past target + d
        // is strictly worse than that base, so the table stops there.
        int d = INT_MAX;
        for (int b : baseCosts) d = min(d, abs(b - target));
        int cap = target + d;
        vector<bool> reach(cap + 1, false);
        reach[0] = true;
        for (int c : toppingCosts) {
            vector<bool> next(cap + 1, false);
            for (int x = 0; x <= cap; x++) {
                if (!reach[x]) continue;
                for (int j = 0; j <= 2; j++) {
                    int y = x + j * c;
                    if (y <= cap) next[y] = true;
                }
            }
            reach = next;
        }
        int best = -1;
        for (int b : baseCosts) {
            for (int t = 0; t <= cap; t++) {
                if (!reach[t]) continue;
                int total = b + t;
                // Closest to target first; on a tie, the lower total.
                if (best < 0 || abs(total - target) < abs(best - target) ||
                    (abs(total - target) == abs(best - target) && total < best)) {
                    best = total;
                }
            }
        }
        return best;
    }
};
