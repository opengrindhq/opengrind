#include <vector>
using namespace std;

class Solution {
public:
    bool canSplitArray(vector<int>& nums, int m) {
        if (nums.size() <= 2) {
            return true;
        }
        for (size_t i = 0; i + 1 < nums.size(); i++) {
            int pairSum = nums[i] + nums[i + 1];
            if (pairSum >= m) {
                return true;
            }
        }
        return false;
    }
};
