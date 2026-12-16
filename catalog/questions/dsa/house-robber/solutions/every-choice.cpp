#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int rob(vector<int>& nums) {
        return bestFrom(nums, 0);
    }

private:
    // The most coins from shop i and every shop after it.
    int bestFrom(const vector<int>& nums, int i) {
        if (i >= (int)nums.size()) {
            return 0;
        }
        int rest = bestFrom(nums, i + 2);  // robbing shop i rules out shop i + 1
        int take = nums[i] + rest;
        int skip = bestFrom(nums, i + 1);
        int best = max(take, skip);
        return best;
    }
};
