#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCoverSum(vector<int>& nums) {
        int n = nums.size();
        int chosen = nums[0] + path(nums, 1, n - 1, false, false);
        int skipped = path(nums, 1, n - 1, true, true);
        return min(chosen, skipped);
    }

private:
    // Cheapest cover of nums[from..to] as a straight line, with optional forced ends.
    int path(vector<int>& nums, int from, int to, bool firstForced, bool lastForced) {
        const int INF = 1000000000;
        int c = nums[from];
        int u = firstForced ? INF : 0;
        for (int i = from + 1; i <= to; i++) {
            int nc = min(c, u) + nums[i];
            u = c;
            c = nc;
        }
        return lastForced ? c : min(c, u);
    }
};
