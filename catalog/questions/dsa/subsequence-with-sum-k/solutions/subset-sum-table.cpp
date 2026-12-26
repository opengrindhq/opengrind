#include <vector>
using namespace std;

class Solution {
public:
    bool hasSubsequenceWithSum(vector<int>& nums, int k) {
        vector<bool> reachable(k + 1, false);
        reachable[0] = true;
        for (int x : nums) {
            // Go down from k, so each number is used at most once.
            for (int s = k; s >= x; s--) {
                int rest = s - x;
                if (reachable[rest]) reachable[s] = true;
            }
        }
        return reachable[k];
    }
};
