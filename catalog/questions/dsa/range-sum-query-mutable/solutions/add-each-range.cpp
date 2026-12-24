#include <vector>
using namespace std;

class NumArray {
    vector<int> nums;

public:
    NumArray(vector<int>& values) : nums(values) {}

    void update(int index, int val) {
        nums[index] = val;
    }

    int sumRange(int left, int right) {
        int total = 0;
        for (int i = left; i <= right; i++) {
            total += nums[i];
        }
        return total;
    }
};
