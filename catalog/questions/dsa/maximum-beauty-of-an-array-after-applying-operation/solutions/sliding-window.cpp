#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    int maximumBeauty(vector<int>& nums, int k) {
        sort(nums.begin(), nums.end());
        int left = 0;
        int max_beauty = 0;
        int max_diff = 2 * k;

        for (int right = 0; right < static_cast<int>(nums.size()); right++) {
            while (nums[right] - nums[left] > max_diff) {
                left++;
            }
            int window_size = right - left + 1;
            if (window_size > max_beauty) {
                max_beauty = window_size;
            }
        }

        return max_beauty;
    }
};
