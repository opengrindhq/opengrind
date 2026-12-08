#include <vector>
using namespace std;

class Solution {
public:
    bool checkPossibility(vector<int>& nums) {
        bool changed = false;
        int n = nums.size();
        for (int i = 0; i + 1 < n; i++) {
            if (nums[i] <= nums[i + 1]) {
                continue;
            }
            if (changed) {
                return false;
            }
            changed = true;
            if (i > 0 && nums[i - 1] > nums[i + 1] && i + 2 < n && nums[i + 2] < nums[i]) {
                return false;
            }
        }
        return true;
    }
};
