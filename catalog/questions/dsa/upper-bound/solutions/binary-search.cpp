#include <vector>
using namespace std;

class Solution {
public:
    int upperBound(vector<int>& nums, int x) {
        int low = 0, high = (int)nums.size();
        while (low < high) {
            int mid = low + (high - low) / 2;
            int value = nums[mid];
            if (value > x) high = mid;  // mid may be the answer, nothing after it can be
            else low = mid + 1;  // neither mid nor anything before it is greater
        }
        return low;
    }
};
