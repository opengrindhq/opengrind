#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int partitionDisjoint(vector<int>& nums) {
        int leftMax = nums[0];    // largest value in the left part
        int runningMax = nums[0]; // largest value seen so far, left part included
        int split = 0;
        for (int i = 1; i < (int)nums.size(); i++) {
            if (nums[i] < leftMax) {
                // This value must join the left part, so the left maximum is the largest value seen so far.
                split = i;
                leftMax = runningMax;
            } else {
                runningMax = max(runningMax, nums[i]);
            }
        }
        return split + 1;
    }
};
