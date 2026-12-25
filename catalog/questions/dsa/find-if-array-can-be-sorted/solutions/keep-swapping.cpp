#include <vector>
using namespace std;

class Solution {
public:
    bool canSortArray(vector<int>& input) {
        vector<int> nums = input;
        int n = nums.size();
        bool changed = true;
        while (changed) {
            changed = false;
            for (int i = 0; i + 1 < n; i++) {
                int left = nums[i], right = nums[i + 1];
                int leftBits = __builtin_popcount(left), rightBits = __builtin_popcount(right);
                if (left > right && leftBits == rightBits) {
                    nums[i] = right;
                    nums[i + 1] = left;
                    changed = true;
                }
            }
        }
        for (int i = 0; i + 1 < n; i++) {
            if (nums[i] > nums[i + 1]) return false;
        }
        return true;
    }
};
