#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCostClimbingStairs(vector<int>& cost) {
        int n = (int)cost.size();
        // best[i] is the least paid to stand on step i, before its own fee. Steps 0 and 1 are free starts.
        vector<int> best(n + 1, 0);
        for (int i = 2; i <= n; i++) {
            int oneDown = i - 1;
            int twoDown = i - 2;
            int fromOne = best[oneDown] + cost[oneDown];
            int fromTwo = best[twoDown] + cost[twoDown];
            best[i] = min(fromOne, fromTwo);
        }
        return best[n];
    }
};
