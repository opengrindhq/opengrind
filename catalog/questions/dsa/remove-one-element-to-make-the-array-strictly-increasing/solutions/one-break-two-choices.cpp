#include <vector>
using namespace std;

class Solution {
public:
    bool canBeIncreasing(vector<int>& nums) {
        for (size_t i = 1; i < nums.size(); i++) {
            if (nums[i - 1] >= nums[i]) {
                return strictlyIncreasingWithout(nums, i - 1) || strictlyIncreasingWithout(nums, i);
            }
        }
        return true;
    }

private:
    bool strictlyIncreasingWithout(vector<int>& nums, size_t skip) {
        bool hasPrev = false;
        int prev = 0;
        for (size_t i = 0; i < nums.size(); i++) {
            if (i == skip) {
                continue;
            }
            if (hasPrev && prev >= nums[i]) {
                return false;
            }
            prev = nums[i];
            hasPrev = true;
        }
        return true;
    }
};
