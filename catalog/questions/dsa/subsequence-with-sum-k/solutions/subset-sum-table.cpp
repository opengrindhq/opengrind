#include <vector>
using namespace std;

class Solution {
public:
    bool hasSubsequenceWithSum(vector<int>& nums, int k) {
        vector<bool> reachable(k + 1, false);
        reachable[0] = true;
        for (int x : nums) {
            for (int s = k; s >= x; s--) {
                if (reachable[s - x]) reachable[s] = true;
            }
        }
        return reachable[k];
    }
};
