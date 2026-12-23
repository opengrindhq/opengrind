#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSubarray(vector<int>& nums, int limit) {
        int n = nums.size();
        int best = 0;
        for (int start = 0; start < n; start++) {
            int low = nums[start], high = nums[start];
            int length = 0;  // the longest run from this start that fits
            for (int end = start; end < n; end++) {
                low = min(low, nums[end]);
                high = max(high, nums[end]);
                int spread = high - low;
                if (spread > limit) {
                    break;  // every longer run holds these two values too
                }
                length = end - start + 1;
            }
            best = max(best, length);
        }
        return best;
    }
};
