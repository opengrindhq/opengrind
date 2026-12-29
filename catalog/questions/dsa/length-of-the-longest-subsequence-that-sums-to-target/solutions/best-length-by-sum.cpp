#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int lengthOfLongestSubsequence(vector<int>& nums, int target) {
        // best[s] is the most values that add up to s, or -1 when no picks reach s yet.
        vector<int> best(target + 1, -1);
        best[0] = 0;
        for (int x : nums) {
            // Go down from target, so x is picked at most once.
            for (int s = target; s >= x; s--) {
                int rest = s - x;  // what the values before x must add up to
                if (best[rest] >= 0) best[s] = max(best[s], best[rest] + 1);
            }
        }
        return best[target];
    }
};
