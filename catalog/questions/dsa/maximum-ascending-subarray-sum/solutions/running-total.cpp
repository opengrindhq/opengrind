#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxAscendingSum(vector<int>& nums) {
        int best = nums[0], current = nums[0];
        for (size_t i = 1; i < nums.size(); i++) {
            current = nums[i] > nums[i - 1] ? current + nums[i] : nums[i];
            best = max(best, current);
        }
        return best;
    }
};
