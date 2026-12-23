#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long countSubarrays(vector<int>& nums, int minK, int maxK) {
        long long total = 0;
        long long bad = -1;      // last index holding a value outside the bounds
        long long lastMin = -1;  // last index holding minK
        long long lastMax = -1;  // last index holding maxK
        for (int r = 0; r < (int)nums.size(); r++) {
            int x = nums[r];
            if (x < minK || x > maxK) bad = r;
            if (x == minK) lastMin = r;
            if (x == maxK) lastMax = r;
            // Runs ending at r start after bad, and no later than the earlier of the two bound positions.
            long long earliest = min(lastMin, lastMax);
            long long starts = max(0LL, earliest - bad);
            total += starts;
        }
        return total;
    }
};
