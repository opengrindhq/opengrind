#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    int maximumBeauty(vector<int>& nums, int k) {
        sort(nums.begin(), nums.end());
        int n = static_cast<int>(nums.size());
        int best = 0;
        int span = 2 * k;
        for (int left = 0; left < n; left++) {
            // nums[left] is the smallest of its group. Count the values within the span above it.
            int size = 0;
            for (int right = left; right < n; right++) {
                int gap = nums[right] - nums[left];
                if (gap <= span) {
                    size++;
                } else {
                    break;
                }
            }
            if (size > best) {
                best = size;
            }
        }
        return best;
    }
};
