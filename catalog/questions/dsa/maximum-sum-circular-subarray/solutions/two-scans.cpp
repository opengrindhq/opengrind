#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maxSubarraySumCircular(vector<int>& nums) {
        int total = nums[0];
        int curMax = nums[0], bestMax = nums[0];
        int curMin = nums[0], bestMin = nums[0];
        for (size_t i = 1; i < nums.size(); i++) {
            int x = nums[i];
            total += x;
            curMax = max(x, curMax + x);
            bestMax = max(bestMax, curMax);
            curMin = min(x, curMin + x);
            bestMin = min(bestMin, curMin);
        }
        if (bestMax < 0) return bestMax;
        return max(bestMax, total - bestMin);
    }
};
