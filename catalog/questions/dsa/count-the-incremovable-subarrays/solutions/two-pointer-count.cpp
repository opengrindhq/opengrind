#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long incremovableSubarrayCount(vector<int>& nums) {
        int n = nums.size();
        // Keeping nums[:i] and nums[j + 1:] works when both are strictly increasing and the two ends fit together.
        int left = 0;
        while (left + 1 < n && nums[left] < nums[left + 1]) left++;
        if (left == n - 1) return (long long)n * (n + 1) / 2;
        int lastStart = left + 1; // starting later would keep a front that stops rising
        int right = n - 1;
        while (right - 1 >= 0 && nums[right - 1] < nums[right]) right--;
        int firstEnd = right - 1; // ending earlier would keep a back that doesn't rise
        long long total = 0;
        int j = firstEnd;
        for (int i = 0; i <= lastStart; i++) {
            // The removed part is nums[i..j]. As i grows, the first valid j never moves left.
            j = max(j, i);
            if (i > 0) {
                int lastKept = nums[i - 1]; // the front's last value must be below the back's first
                while (j < n - 1 && lastKept >= nums[j + 1]) j++;
            }
            int works = n - j;
            total += works;
        }
        return total;
    }
};
