#include <vector>
using namespace std;

class Solution {
public:
    int findPeakElement(vector<int>& nums) {
        int lo = 0, hi = (int)nums.size() - 1;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            int value = nums[mid], after = nums[mid + 1];
            if (value < after) {
                lo = mid + 1;  // a climb: a peak lies after mid
            } else {
                hi = mid;  // a fall: mid may be the peak, so keep it
            }
        }
        return lo;
    }
};
