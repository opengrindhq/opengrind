#include <vector>
using namespace std;

class Solution {
public:
    int findTargetSumWays(vector<int>& nums, int target) {
        return walk(nums, target, 0, 0);
    }

private:
    int walk(const vector<int>& nums, int target, int i, int running) {
        if (i == (int)nums.size()) return running == target ? 1 : 0;
        int plus = walk(nums, target, i + 1, running + nums[i]);
        int minus = walk(nums, target, i + 1, running - nums[i]);
        int count = plus + minus;
        return count;
    }
};
