#include <vector>
using namespace std;

class Solution {
public:
    vector<int> ascendingFlags(vector<int>& nums) {
        // shifted[i] is the element before nums[i]. Its first value is only a filler.
        vector<int> shifted(nums);
        for (size_t i = 1; i < nums.size(); i++) shifted[i] = nums[i - 1];
        vector<int> flags(nums.size(), 0);
        if (!nums.empty()) flags[0] = 1;
        for (size_t i = 1; i < nums.size(); i++) {
            int before = shifted[i];
            int flag = nums[i] > before ? 1 : 0;
            flags[i] = flag;
        }
        return flags;
    }
};
