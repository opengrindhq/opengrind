#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestMonotonicSubarray(vector<int>& nums) {
        int n = nums.size();
        int best = 1; // a single value is always a steady stretch
        for (int start = 0; start < n; start++) {
            for (int end = start + 1; end < n; end++) {
                int length = end - start + 1;
                bool allRise = true, allFall = true;
                for (int k = start + 1; k <= end; k++) {
                    if (nums[k] <= nums[k - 1]) allRise = false;
                    if (nums[k] >= nums[k - 1]) allFall = false;
                }
                bool steady = allRise || allFall;
                if (steady) best = max(best, length);
            }
        }
        return best;
    }
};
