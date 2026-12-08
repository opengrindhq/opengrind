#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findLengthOfLCIS(vector<int>& nums) {
        int best = 1;
        int run = 1;
        for (size_t i = 1; i < nums.size(); i++) {
            if (nums[i] > nums[i - 1]) {
                run++;
            } else {
                run = 1;
            }
            best = max(best, run);
        }
        return best;
    }
};
