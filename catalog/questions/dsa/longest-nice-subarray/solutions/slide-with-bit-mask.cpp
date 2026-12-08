#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestNiceSubarray(vector<int>& nums) {
        int best = 0, left = 0, used = 0;
        for (int right = 0; right < (int)nums.size(); right++) {
            // The window's values share no bits, so XOR removes exactly the leftmost value's bits.
            while (used & nums[right]) {
                used ^= nums[left];
                left++;
            }
            used |= nums[right];
            best = max(best, right - left + 1);
        }
        return best;
    }
};
