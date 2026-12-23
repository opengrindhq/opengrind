#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minFrogCost(vector<int>& heights, int k) {
        int n = heights.size();
        // cost[i] is the least total cost to reach stair i.
        vector<int> cost(n, 0);
        for (int i = 1; i < n; i++) {
            int best = INT_MAX;
            // The last jump onto stair i came from one of the up to k stairs before it.
            for (int j = max(0, i - k); j < i; j++) {
                int jump = abs(heights[i] - heights[j]);
                int total = cost[j] + jump;
                best = min(best, total);
            }
            cost[i] = best;
        }
        return cost[n - 1];
    }
};
