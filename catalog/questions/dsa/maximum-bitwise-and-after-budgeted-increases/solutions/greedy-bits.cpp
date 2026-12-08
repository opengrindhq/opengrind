#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long costTo(long long x, long long mask) {
        if ((x & mask) == mask) return 0;
        for (int p = 0; p < 31; p++) {
            if ((x >> p) & 1) continue;
            long long high = mask >> (p + 1);
            if (((x >> (p + 1)) & high) != high) continue;
            long long y = ((x >> (p + 1)) << (p + 1)) | (1LL << p) | (mask & ((1LL << p) - 1));
            return y - x;
        }
        return 0;
    }

    int maxBudgetedAnd(vector<int>& capacities, int deploymentSize, int budget) {
        long long answer = 0;
        for (int bit = 30; bit >= 0; bit--) {
            long long candidate = answer | (1LL << bit);
            vector<long long> costs;
            for (int x : capacities) costs.push_back(costTo(x, candidate));
            sort(costs.begin(), costs.end());
            long long total = 0;
            for (int i = 0; i < deploymentSize; i++) total += costs[i];
            if (total <= budget) answer = candidate;
        }
        return (int)answer;
    }
};
