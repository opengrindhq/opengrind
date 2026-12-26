#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumDifference(vector<int>& nums, int k) {
        if (k <= 1) return 0;
        sort(nums.begin(), nums.end());
        int best = nums[k - 1] - nums[0];
        for (int i = 1; i + k - 1 < (int)nums.size(); i++) {
            int end = i + k - 1;
            int spread = nums[end] - nums[i];
            best = min(best, spread);
        }
        return best;
    }
};
