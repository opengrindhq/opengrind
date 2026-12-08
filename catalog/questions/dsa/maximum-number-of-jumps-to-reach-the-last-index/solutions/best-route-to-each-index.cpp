#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumJumps(vector<int>& nums, int target) {
        int n = nums.size();
        vector<int> jumps(n, -1);
        jumps[0] = 0;
        for (int j = 1; j < n; j++) {
            for (int i = 0; i < j; i++) {
                long long gap = (long long)nums[j] - nums[i];
                if (jumps[i] >= 0 && llabs(gap) <= target) {
                    jumps[j] = max(jumps[j], jumps[i] + 1);
                }
            }
        }
        return jumps[n - 1];
    }
};
