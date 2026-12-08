#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestMonotonicSubarray(vector<int>& nums) {
        int best = 1, rising = 1, falling = 1;
        for (size_t i = 1; i < nums.size(); i++) {
            if (nums[i] > nums[i - 1]) {
                rising++;
                falling = 1;
            } else if (nums[i] < nums[i - 1]) {
                falling++;
                rising = 1;
            } else {
                rising = 1;
                falling = 1;
            }
            best = max(best, max(rising, falling));
        }
        return best;
    }
};
