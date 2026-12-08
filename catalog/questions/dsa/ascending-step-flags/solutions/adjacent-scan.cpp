#include <vector>
using namespace std;

class Solution {
public:
    vector<int> ascendingFlags(vector<int>& nums) {
        vector<int> flags(nums.size(), 0);
        if (!nums.empty()) flags[0] = 1;
        for (size_t i = 1; i < nums.size(); i++) {
            flags[i] = nums[i] > nums[i - 1] ? 1 : 0;
        }
        return flags;
    }
};
