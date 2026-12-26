#include <vector>
using namespace std;

class Solution {
public:
    int peakIndexInMountainArray(vector<int>& arr) {
        int lo = 0, hi = (int)arr.size() - 1;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int value = arr[mid], after = arr[mid + 1];
            if (value < after) {
                lo = mid + 1;  // still climbing: the peak is after mid
            } else {
                hi = mid;  // falling: mid may be the peak, so keep it
            }
        }
        return lo;
    }
};
