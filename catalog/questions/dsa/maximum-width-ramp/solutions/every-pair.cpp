#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxWidthRamp(vector<int>& nums) {
        int best = 0;
        int n = nums.size();
        for (int p = 0; p < n; p++) {
            int widest = 0;  // the widest ramp that starts at p
            for (int q = p + 1; q < n; q++) {
                if (nums[p] <= nums[q]) {
                    widest = q - p;
                }
            }
            best = max(best, widest);
        }
        return best;
    }
};
