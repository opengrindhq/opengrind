#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int closestCost(vector<int>& baseCosts, vector<int>& toppingCosts, int target) {
        // The closest single base is d away from target. A topping sum past target + d makes a
        // dessert strictly worse than that base, so the table stops there.
        int d = INT_MAX;
        for (int base : baseCosts) d = min(d, abs(base - target));
        int cap = target + d;
        vector<bool> reach(cap + 1, false);  // reach[x]: the toppings so far can add up to exactly x
        reach[0] = true;
        for (int i = 0; i < (int)toppingCosts.size(); i++) {
            int cost = toppingCosts[i];
            vector<bool> after(cap + 1, false);
            for (int x = 0; x <= cap; x++) {
                if (!reach[x]) continue;
                for (int count = 0; count <= 2; count++) {
                    int y = x + count * cost;
                    if (y <= cap) after[y] = true;
                }
            }
            reach = after;
        }
        int best = baseCosts[0];
        for (int base : baseCosts) {
            for (int x = 0; x <= cap; x++) {
                if (!reach[x]) continue;
                int total = base + x;
                int bestGap = abs(best - target);
                int gap = abs(total - target);
                // Closest to target first; on a tie, the lower total.
                if (gap < bestGap || (gap == bestGap && total < best)) best = total;
            }
        }
        return best;
    }
};
