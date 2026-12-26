#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    int maximumBeauty(vector<int>& nums, int k) {
        sort(nums.begin(), nums.end());
        int left = 0;
        int best = 0;
        int span = 2 * k;

        for (int right = 0; right < static_cast<int>(nums.size()); right++) {
            while (nums[right] - nums[left] > span) {
                left++;
            }
            int size = right - left + 1;
            if (size > best) {
                best = size;
            }
        }

        return best;
    }
};
