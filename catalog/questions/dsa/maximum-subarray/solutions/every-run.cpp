#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSubArray(vector<int>& nums) {
        int n = (int)nums.size();
        int best = nums[0];
        for (int start = 0; start < n; start++) {
            int total = 0;
            for (int end = start; end < n; end++) {
                total += nums[end];  // the run from start to end
                best = max(best, total);
            }
        }
        return best;
    }
};
