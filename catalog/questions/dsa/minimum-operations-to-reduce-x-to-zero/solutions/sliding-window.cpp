#include <algorithm>
#include <vector>

class Solution {
public:
    int minOperations(std::vector<int>& nums, int x) {
        long long total = 0;
        for (int v : nums) total += v;
        long long target = total - x;
        if (target < 0) return -1;

        int best = -1;
        int left = 0;
        long long window = 0;
        for (int right = 0; right < (int)nums.size(); right++) {
            window += nums[right];
            while (window > target) {
                window -= nums[left++];
            }
            if (window == target) {
                best = std::max(best, right - left + 1);
            }
        }
        return best < 0 ? -1 : (int)nums.size() - best;
    }
};
