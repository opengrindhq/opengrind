#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minFrogCost(vector<int>& heights, int k) {
        int n = heights.size();
        vector<int> dp(n, 0);
        for (int i = 1; i < n; i++) {
            int best = INT_MAX;
            for (int j = max(0, i - k); j < i; j++) {
                best = min(best, dp[j] + abs(heights[i] - heights[j]));
            }
            dp[i] = best;
        }
        return dp[n - 1];
    }
};
