#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
    int best = 0;

    void choose(const vector<int>& toppingCosts, int target, int i, int total) {
        if (i == (int)toppingCosts.size() || total >= target) {
            // Every topping is decided, or the target is reached and more toppings only move away from it.
            int bestGap = abs(best - target);
            int gap = abs(total - target);
            // Closest to target first; on a tie, the lower total.
            if (gap < bestGap || (gap == bestGap && total < best)) best = total;
            return;
        }
        int cost = toppingCosts[i];
        for (int count = 0; count <= 2; count++) {
            choose(toppingCosts, target, i + 1, total + count * cost);
        }
    }

public:
    int closestCost(vector<int>& baseCosts, vector<int>& toppingCosts, int target) {
        best = baseCosts[0];
        for (int base : baseCosts) choose(toppingCosts, target, 0, base);
        return best;
    }
};
