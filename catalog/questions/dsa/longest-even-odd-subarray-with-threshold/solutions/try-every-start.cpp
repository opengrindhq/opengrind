#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int longestAlternatingSubarray(vector<int>& nums, int threshold) {
        int best = 0;
        int n = (int)nums.size();
        for (int l = 0; l < n; l++) {
            bool starts = nums[l] % 2 == 0 && nums[l] <= threshold;
            if (!starts) {
                continue;
            }
            int length = 1;
            for (int r = l + 1; r < n; r++) {
                if (nums[r] > threshold || nums[r] % 2 == nums[r - 1] % 2) {
                    break;
                }
                length++;
            }
            best = max(best, length);
        }
        return best;
    }
};
