#include <vector>
using namespace std;

class Solution {
public:
    bool canPartitionKSubsets(vector<int>& nums, int k) {
        int total = 0;
        for (int x : nums) total += x;
        if (total % k != 0) return false;
        int target = total / k;
        int n = nums.size();
        // sums[m]: the total of the numbers picked by the subset m.
        vector<int> sums(1 << n, 0);
        for (int m = 1; m < (1 << n); m++) {
            for (int i = 0; i < n; i++) {
                if ((m >> i) & 1) {
                    sums[m] = sums[m ^ (1 << i)] + nums[i];
                    break;
                }
            }
        }
        // reachable[m]: the numbers in m can be lined up so that no group ever runs past the target.
        vector<bool> reachable(1 << n, false);
        reachable[0] = true;
        for (int m = 0; m < (1 << n); m++) {
            if (!reachable[m]) continue;
            int filled = sums[m] % target; // what the open group holds
            int room = target - filled;
            for (int i = 0; i < n; i++) {
                if (((m >> i) & 1) == 0 && nums[i] <= room) {
                    reachable[m | (1 << i)] = true;
                }
            }
        }
        return reachable[(1 << n) - 1];
    }
};
