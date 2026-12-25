#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestNiceSubarray(vector<int>& nums) {
        int best = 0, left = 0;
        int used = 0;  // every bit that some value in the window has
        for (int right = 0; right < (int)nums.size(); right++) {
            int x = nums[right];
            int clash = used & x;
            while (clash != 0) {
                used ^= nums[left];  // the window's values share no bits, so only the leftmost value's bits go
                left++;
                clash = used & x;
            }
            used |= x;
            int length = right - left + 1;
            best = max(best, length);
        }
        return best;
    }
};
