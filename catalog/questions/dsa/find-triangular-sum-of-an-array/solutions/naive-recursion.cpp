#include <vector>
using namespace std;

class Solution {
public:
    int triangularSum(vector<int>& nums) {
        int rounds = (int)nums.size() - 1;
        return value(nums, rounds, 0);
    }

private:
    // The entry at this index after `level` rounds, found with no saved results.
    int value(const vector<int>& nums, int level, int index) {
        if (level == 0) return nums[index];
        int left = value(nums, level - 1, index);
        int right = value(nums, level - 1, index + 1);
        int total = left + right;
        int digit = total % 10;
        return digit;
    }
};
