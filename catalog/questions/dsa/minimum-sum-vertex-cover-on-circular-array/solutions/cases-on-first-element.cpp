#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCoverSum(vector<int>& nums) {
        int n = nums.size();
        // First number picked: the rest is a line with free ends.
        int rest = path(nums, 1, n - 1, false, false);
        int withFirst = nums[0] + rest;
        // First number left out: both its neighbours, the ends of the line, must be picked.
        int withoutFirst = path(nums, 1, n - 1, true, true);
        return min(withFirst, withoutFirst);
    }

private:
    // Smallest total for nums[lo..hi] as a straight line. A forced end must be picked.
    int path(vector<int>& nums, int lo, int hi, bool firstForced, bool lastForced) {
        const int INF = 1000000000;
        // pick: the smallest total so far if this number is picked. leave: if it is left out.
        int pick = nums[lo];
        int leave = firstForced ? INF : 0;
        for (int i = lo + 1; i <= hi; i++) {
            int value = nums[i];
            int cheaper = min(pick, leave);
            leave = pick;
            pick = cheaper + value;
        }
        return lastForced ? pick : min(pick, leave);
    }
};
