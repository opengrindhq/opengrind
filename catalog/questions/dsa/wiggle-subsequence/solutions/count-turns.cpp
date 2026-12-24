#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int wiggleMaxLength(vector<int>& nums) {
        // The longest zigzag so far with a rise last, with a fall last, and of either kind.
        int up = 1;
        int down = 1;
        int longest = 1;
        for (size_t i = 1; i < nums.size(); i++) {
            int before = nums[i - 1];
            int now = nums[i];
            if (now > before) {
                up = down + 1;
            } else if (now < before) {
                down = up + 1;
            }
            longest = max(up, down);
        }
        return longest;
    }
};
