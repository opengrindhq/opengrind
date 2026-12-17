#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int rob(vector<int>& nums) {
        int n = (int)nums.size();
        // best[k]: the most coins from the first k shops. No shops, no coins.
        vector<int> best(n + 1, 0);
        for (int k = 1; k <= n; k++) {
            int money = nums[k - 1];
            int skip = best[k - 1];
            int rest = k > 1 ? best[k - 2] : 0;  // robbing this shop rules out the one before
            int take = rest + money;
            best[k] = max(take, skip);
        }
        return best[n];
    }
};
