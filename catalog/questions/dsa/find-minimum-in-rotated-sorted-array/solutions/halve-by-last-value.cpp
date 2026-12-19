#include <vector>
using namespace std;

class Solution {
public:
    int findMin(vector<int>& nums) {
        int lo = 0, hi = (int)nums.size() - 1;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int middle = nums[mid], last = nums[hi];
            // A drop lies between them, so the smallest value is after the middle.
            if (middle > last) lo = mid + 1;
            // The list climbs from the middle to the end of the range: nothing after the middle is smaller.
            else hi = mid;
        }
        return nums[lo];
    }
};
