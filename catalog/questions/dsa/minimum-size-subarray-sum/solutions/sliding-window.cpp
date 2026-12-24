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
            int value = nums[right];
            total += value;
            while (total >= target) {
                int length = right - left + 1;
                best = min(best, length);
                int dropped = nums[left];
                left++;
                total -= dropped;
            }
        }
        return best <= count ? best : 0;
    }
};
