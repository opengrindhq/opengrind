#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSubarray(vector<int>& nums) {
        int left = 0, zeros = 0, best = 0;  // zeros counts the zeros inside the window [left, right]
        for (int right = 0; right < (int)nums.size(); right++) {
            if (nums[right] == 0) zeros++;
            while (zeros > 1) {
                if (nums[left] == 0) zeros--;
                left++;
            }
            int length = right - left + 1;
            best = max(best, length);
        }
        // One element must be removed: a zero inside the window, or a 1 when there is none.
        return best - 1;
    }
};
