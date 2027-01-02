#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int sumAdjacentAbsDiffs(vector<int>& nums, int lo, int hi) {
        if (lo >= hi) return 0;
        int mid = lo + (hi - lo) / 2;
        // The crossing pair has one value in each half, so neither half can count it.
        int crossing = abs(nums[mid + 1] - nums[mid]);
        int left = sumAdjacentAbsDiffs(nums, lo, mid);
        int right = sumAdjacentAbsDiffs(nums, mid + 1, hi);
        int total = left + right + crossing;
        return total;
    }
};
