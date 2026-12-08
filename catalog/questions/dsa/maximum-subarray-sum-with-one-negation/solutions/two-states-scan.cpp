#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSumWithOneNegation(vector<int>& nums) {
        int keep = nums[0];
        int flip = -nums[0];
        int best = max(keep, flip);
        for (size_t i = 1; i < nums.size(); i++) {
            int x = nums[i];
            int newKeep = max(keep + x, x);
            int newFlip = max({flip + x, keep - x, -x});
            keep = newKeep;
            flip = newFlip;
            best = max({best, keep, flip});
        }
        return best;
    }
};
