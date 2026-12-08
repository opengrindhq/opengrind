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
        int right = n - 1;
        while (right - 1 >= 0 && nums[right - 1] < nums[right]) right--;
        long long total = 0;
        int j = 0;
        for (int i = 0; i <= left + 1; i++) {
            // The removed part is nums[i..j]. As i grows, the first valid j never moves left.
            j = max(j, max(i, right - 1));
            while (j < n - 1 && i > 0 && !(nums[i - 1] < nums[j + 1])) j++;
            total += n - j;
        }
        return total;
    }
};
