#include <vector>
using namespace std;

class Solution {
public:
    int getLargestOutlier(vector<int>& nums) {
        long long total = 0;
        for (int x : nums) total += x;
        int n = (int)nums.size();
        bool found = false;
        int best = 0;
        for (int a = 0; a < n; a++) {
            for (int b = 0; b < n; b++) {
                if (a == b) continue;
                // The sum element is nums[a], the outlier is nums[b], and everything else must add up to nums[a].
                long long rest = total - nums[a] - nums[b];
                if (rest == nums[a]) {
                    if (!found || nums[b] > best) {
                        best = nums[b];
                        found = true;
                    }
                }
            }
        }
        return best;
    }
};
