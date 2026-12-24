#include <algorithm>
#include <vector>

class Solution {
public:
    int minOperations(std::vector<int>& nums, int x) {
        long long total = 0;
        for (int v : nums) total += v;
        long long target = total - x;  // what stays must add up to this
        if (target < 0) return -1;

        int best = -1;
        int left = 0;
        long long window = 0;  // the sum of nums[left..right]
        for (int right = 0; right < (int)nums.size(); right++) {
            int value = nums[right];
            window += value;
            while (window > target) {
                int dropped = nums[left];
                window -= dropped;
                left++;
            }
            if (window == target) {
                int length = right - left + 1;
                best = std::max(best, length);
            }
        }
        return best < 0 ? -1 : (int)nums.size() - best;
    }
};
