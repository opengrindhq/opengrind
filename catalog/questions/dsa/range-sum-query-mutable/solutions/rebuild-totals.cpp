#include <vector>
using namespace std;

class NumArray {
    vector<int> nums;
    vector<int> totals;

    void rebuild() {
        totals.clear();
        int running = 0;
        for (int x : nums) {
            running += x;
            totals.push_back(running);
        }
    }

public:
    NumArray(vector<int>& values) : nums(values) {
        rebuild();
    }

    void update(int index, int val) {
        nums[index] = val;
        rebuild();
    }

    int sumRange(int left, int right) {
        int upToRight = totals[right];
        int before = left > 0 ? totals[left - 1] : 0;
        return upToRight - before;
    }
};
