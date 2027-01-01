#include <vector>
using namespace std;

class Solution {
public:
    vector<int> ascendingFlags(vector<int>& nums) {
        vector<int> flags(nums.size(), 0);
        if (!nums.empty()) flags[0] = 1;
        for (size_t i = 1; i < nums.size(); i++) {
            int before = nums[i - 1];
            int flag = nums[i] > before ? 1 : 0;
            flags[i] = flag;
        }
        return flags;
    }
};
