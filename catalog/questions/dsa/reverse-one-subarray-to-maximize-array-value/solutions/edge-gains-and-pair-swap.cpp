#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxValueAfterReverse(vector<int>& nums) {
        int n = nums.size();
        long long base = 0;
        for (int i = 0; i + 1 < n; i++) base += llabs((long long)nums[i] - nums[i + 1]);
        long long gain = 0;
        for (int i = 0; i + 1 < n; i++) {
            gain = max(gain, llabs((long long)nums[0] - nums[i + 1]) - llabs((long long)nums[i] - nums[i + 1]));
            gain = max(gain, llabs((long long)nums[n - 1] - nums[i]) - llabs((long long)nums[i] - nums[i + 1]));
        }
        long long low = LLONG_MAX, high = LLONG_MIN;
        for (int i = 0; i + 1 < n; i++) {
            low = min(low, (long long)max(nums[i], nums[i + 1]));
            high = max(high, (long long)min(nums[i], nums[i + 1]));
        }
        gain = max(gain, 2 * (high - low));
        return base + gain;
    }
};
