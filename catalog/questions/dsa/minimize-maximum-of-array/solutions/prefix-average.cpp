#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimizeArrayValue(vector<int>& nums) {
        long long best = 0, total = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            total += nums[i];
            best = max(best, (total + i) / (i + 1));
        }
        return (int)best;
    }
};
