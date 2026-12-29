#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCostToReach(vector<int>& costs, int minWeight) {
        int n = costs.size();
        // dp[total] is the lowest cost to reach a weight of total or more.
        vector<int> dp(minWeight + 1, 0), left(n), ways(n);
        for (int total = 1; total <= minWeight; total++) {
            // Buy each item last. What it leaves to reach is never below zero.
            for (int i = 0; i < n; i++) {
                left[i] = max(0, total - (1 << i));
                ways[i] = costs[i] + dp[left[i]];
            }
            int best = *min_element(ways.begin(), ways.end());
            dp[total] = best;
        }
        return dp[minWeight];
    }
};
