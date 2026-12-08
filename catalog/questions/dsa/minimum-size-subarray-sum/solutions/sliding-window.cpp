#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minSubArrayLen(int target, vector<int>& nums) {
        int count = nums.size();
        int best = count + 1;
        int left = 0;
        long long total = 0;
        for (int right = 0; right < count; right++) {
            total += nums[right];
            while (total >= target) {
                best = min(best, right - left + 1);
                total -= nums[left];
                left++;
            }
        }
        return best <= count ? best : 0;
    }
};
