#include <vector>
using namespace std;

class Solution {
public:
    int singleNonDuplicate(vector<int>& nums) {
        // Walk the pairs from the left; the first two that don't match start with the single value.
        for (int i = 0; i + 1 < (int)nums.size(); i += 2) {
            int value = nums[i], after = nums[i + 1];
            if (value != after) return value;
        }
        return nums.back();  // every pair matched, so the last value is alone
    }
};
