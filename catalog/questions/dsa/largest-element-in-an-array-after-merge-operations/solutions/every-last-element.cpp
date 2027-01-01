#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxArrayValue(vector<int>& nums) {
        long long best = 0;
        for (int last = 0; last < (int)nums.size(); last++) {
            long long total = nums[last];
            int before = last - 1;
            while (before >= 0 && nums[before] <= total) {
                total += nums[before];
                before--;
            }
            best = max(best, total);
        }
        return best;
    }
};
