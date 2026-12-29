#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    // The smallest raise that makes x contain every bit of mask.
    long long costTo(long long x, long long mask) {
        if ((x & mask) == mask) return 0;
        for (int p = 0; p < 31; p++) {
            if ((x >> p) & 1) continue; // already a one, so it can't turn on
            long long high = mask >> (p + 1);
            if (((x >> (p + 1)) & high) != high) continue; // a bit further left is missing
            // Keep x above p, turn p on, and copy mask below it.
            long long y = ((x >> (p + 1)) << (p + 1)) | (1LL << p) | (mask & ((1LL << p) - 1));
            long long cost = y - x;
            return cost;
        }
        return 0;
    }

    int maxBudgetedAnd(vector<int>& capacities, int deploymentSize, int budget) {
        // No raise can get past top.
        long long top = (long long)*max_element(capacities.begin(), capacities.end()) + budget;
        for (long long target = top; target >= 0; target--) {
            vector<long long> costs;
            for (int x : capacities) costs.push_back(costTo(x, target));
            sort(costs.begin(), costs.end());
            long long total = 0;
            for (int i = 0; i < deploymentSize; i++) total += costs[i];
            if (total <= budget) return (int)target;
        }
        return 0;
    }
};
