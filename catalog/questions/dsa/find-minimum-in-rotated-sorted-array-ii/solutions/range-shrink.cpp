#include <vector>
using namespace std;

class Solution {
public:
    int findMin(vector<int>& nums) {
        int lo = 0, hi = (int)nums.size() - 1;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int middle = nums[mid], last = nums[hi];
            if (middle < last) {
                // The list never steps down from the middle to hi: nothing after the middle is smaller.
                hi = mid;
            } else if (middle > last) {
                // The drop lies between them, so the smallest value is after the middle.
                lo = mid + 1;
            } else {
                // A tie: the drop could be on either side, but the middle keeps a copy of the last value.
                hi--;
            }
        }
        return nums[lo];
    }
};
