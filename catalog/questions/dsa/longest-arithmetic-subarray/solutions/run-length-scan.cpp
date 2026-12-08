#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestArithmeticSubarray(vector<int>& nums) {
        int best = 2, run = 2;
        int step = nums[1] - nums[0];
        for (size_t i = 2; i < nums.size(); i++) {
            int newStep = nums[i] - nums[i - 1];
            if (newStep == step) {
                run++;
            } else {
                step = newStep;
                run = 2;
            }
            best = max(best, run);
        }
        return best;
    }
};
