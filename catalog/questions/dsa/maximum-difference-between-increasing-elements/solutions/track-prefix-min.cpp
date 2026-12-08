#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    int maximumDifference(vector<int>& nums) {
        int min_val = nums[0];
        int best = -1;
        for (size_t i = 1; i < nums.size(); i++) {
            if (nums[i] > min_val) {
                best = max(best, nums[i] - min_val);
            } else {
                min_val = nums[i];
            }
        }
        return best;
    }
};
