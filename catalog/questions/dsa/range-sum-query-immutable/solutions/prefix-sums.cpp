#include <vector>
using namespace std;

class NumArray {
    // totals[k] is the sum of the first k numbers, so totals[0] is zero.
    vector<int> totals;

public:
    NumArray(vector<int>& nums) : totals(nums.size() + 1, 0) {
        for (size_t i = 0; i < nums.size(); i++) totals[i + 1] = totals[i] + nums[i];
    }

    int sumRange(int left, int right) {
        int upToRight = totals[right + 1];
        int before = totals[left];
        return upToRight - before;
    }
};
