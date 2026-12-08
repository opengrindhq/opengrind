#include <vector>
using namespace std;

class Solution {
public:
    int missingElement(vector<int>& nums, int k) {
        int lo = 0, hi = (int)nums.size();
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            if (nums[mid] - nums[0] - mid >= k) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return nums[0] + k + lo - 1;
    }
};
