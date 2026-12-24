#include <vector>
using namespace std;

class Solution {
public:
    bool isMonotonic(vector<int>& nums) {
        bool rose = false, fell = false;
        for (size_t i = 1; i < nums.size(); i++) {
            int prev = nums[i - 1], cur = nums[i];
            if (cur > prev) rose = true;
            else if (cur < prev) fell = true;
            if (rose && fell) return false;
        }
        return true;
    }
};
