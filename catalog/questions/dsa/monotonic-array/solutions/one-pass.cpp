#include <vector>
using namespace std;

class Solution {
public:
    bool isMonotonic(vector<int>& nums) {
        bool rose = false, fell = false;
        for (size_t i = 1; i < nums.size(); i++) {
            if (nums[i] > nums[i - 1]) rose = true;
            else if (nums[i] < nums[i - 1]) fell = true;
            if (rose && fell) return false;
        }
        return true;
    }
};
