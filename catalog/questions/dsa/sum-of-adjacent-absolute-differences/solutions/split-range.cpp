#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int sumAdjacentAbsDiffs(vector<int>& nums, int lo, int hi) {
        if (lo >= hi) return 0;
        int mid = lo + (hi - lo) / 2;
        return sumAdjacentAbsDiffs(nums, lo, mid) + sumAdjacentAbsDiffs(nums, mid + 1, hi) + abs(nums[mid + 1] - nums[mid]);
    }
};
