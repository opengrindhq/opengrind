#include <vector>
using namespace std;

class Solution {
public:
    int singleNonDuplicate(vector<int>& nums) {
        int lo = 0, hi = (int)nums.size() - 1;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int even = mid % 2 == 0 ? mid : mid - 1;
            // Before the single value a pair starts at every even position; from it on, none does.
            int value = nums[even], after = nums[even + 1];
            if (value == after) {
                lo = even + 2;
            } else {
                hi = even;
            }
        }
        return nums[lo];
    }
};
