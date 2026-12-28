#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumDifference(vector<int>& nums, int k) {
        int best = INT_MAX;
        int n = static_cast<int>(nums.size());
        for (int left = 0; left < n; left++) {
            int cur = 0;
            for (int right = left; right < n; right++) {
                cur |= nums[right];  // the OR of the part from left to right
                int gap = abs(k - cur);
                best = min(best, gap);
            }
        }
        return best;
    }
};
