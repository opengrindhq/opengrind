#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numSubarrayBoundedMax(vector<int>& nums, int left, int right) {
        int total = 0, lastBlocker = -1, lastInside = -1;
        for (int i = 0; i < (int)nums.size(); i++) {
            if (nums[i] > right) lastBlocker = i;
            else if (nums[i] >= left) lastInside = i;
            int starts = max(0, lastInside - lastBlocker);
            total += starts;
        }
        return total;
    }
};
