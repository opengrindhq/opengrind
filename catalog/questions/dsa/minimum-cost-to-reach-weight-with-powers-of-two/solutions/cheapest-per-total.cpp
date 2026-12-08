#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCostToReach(vector<int>& costs, int minWeight) {
        vector<int> dp(minWeight + 1, 0);
        for (int total = 1; total <= minWeight; total++) {
            int best = 2000000000;
            for (int i = 0; i < (int)costs.size(); i++) {
                int prev = max(0, total - (1 << i));
                best = min(best, costs[i] + dp[prev]);
            }
            dp[total] = best;
        }
        return dp[minWeight];
    }
};
