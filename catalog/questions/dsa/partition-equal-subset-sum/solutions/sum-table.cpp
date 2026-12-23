#include <vector>
using namespace std;

class Solution {
public:
    bool canPartition(vector<int>& nums) {
        int total = 0;
        for (int x : nums) total += x;
        if (total % 2 != 0) return false;
        int target = total / 2;
        vector<bool> reach(target + 1, false);
        reach[0] = true;
        for (int x : nums) {
            // Go down from the target so each number is used at most once.
            for (int s = target; s >= x; s--) {
                int rest = s - x;
                if (reach[rest]) reach[s] = true;
            }
        }
        return reach[target];
    }
};
