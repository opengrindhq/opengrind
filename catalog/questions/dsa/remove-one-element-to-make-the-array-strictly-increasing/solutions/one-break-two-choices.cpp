#include <vector>
using namespace std;

class Solution {
public:
    bool canBeIncreasing(vector<int>& nums) {
        for (size_t i = 1; i < nums.size(); i++) {
            int before = nums[i - 1];
            int after = nums[i];
            if (before >= after) {
                return strictlyIncreasingWithout(nums, i - 1) || strictlyIncreasingWithout(nums, i);
            }
        }
        return true;
    }

private:
    bool strictlyIncreasingWithout(vector<int>& nums, size_t skip) {
        bool hasPrev = false;
        int prev = 0;
        for (size_t j = 0; j < nums.size(); j++) {
            if (j == skip) {
                continue;
            }
            int value = nums[j];
            if (hasPrev && prev >= value) {
                return false;
            }
            prev = value;
            hasPrev = true;
        }
        return true;
    }
};
