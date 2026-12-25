#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestMonotonicSubarray(vector<int>& nums) {
        int best = 1, climb = 1, drop = 1;
        for (size_t i = 1; i < nums.size(); i++) {
            int before = nums[i - 1], now = nums[i];
            if (now > before) {
                climb++;
                drop = 1;
            } else if (now < before) {
                drop++;
                climb = 1;
            } else {
                climb = 1;
                drop = 1;
            }
            best = max(best, max(climb, drop));
        }
        return best;
    }
};
