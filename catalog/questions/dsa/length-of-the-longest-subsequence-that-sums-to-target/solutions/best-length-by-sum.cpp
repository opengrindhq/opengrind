#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int lengthOfLongestSubsequence(vector<int>& nums, int target) {
        // best[s] is the most values that add up to s, or -1 when no picks reach s yet.
        vector<int> best(target + 1, -1);
        best[0] = 0;
        for (int x : nums)
            for (int s = target; s >= x; s--)
                if (best[s - x] >= 0) best[s] = max(best[s], best[s - x] + 1);
        return best[target];
    }
};
