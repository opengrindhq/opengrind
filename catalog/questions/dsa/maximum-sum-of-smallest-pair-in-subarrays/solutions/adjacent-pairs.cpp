#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSmallestPairSum(vector<int>& nums) {
        int best = 0;
        for (size_t i = 0; i + 1 < nums.size(); i++) {
            best = max(best, nums[i] + nums[i + 1]);
        }
        return best;
    }
};
