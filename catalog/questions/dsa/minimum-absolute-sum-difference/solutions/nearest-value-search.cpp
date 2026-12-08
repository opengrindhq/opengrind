#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minAbsoluteSumDiff(vector<int>& nums1, vector<int>& nums2) {
        const long long MOD = 1000000007LL;
        vector<int> ordered(nums1);
        sort(ordered.begin(), ordered.end());
        long long total = 0, bestDrop = 0;
        for (size_t i = 0; i < nums1.size(); i++) {
            long long gap = (long long)nums1[i] - nums2[i];
            if (gap < 0) gap = -gap;
            total += gap;
            long long target = nums2[i];
            auto at = lower_bound(ordered.begin(), ordered.end(), nums2[i]);
            long long nearest = gap;
            if (at != ordered.end()) {
                long long d = (long long)*at - target;
                nearest = min(nearest, d < 0 ? -d : d);
            }
            if (at != ordered.begin()) {
                long long d = (long long)*(at - 1) - target;
                nearest = min(nearest, d < 0 ? -d : d);
            }
            bestDrop = max(bestDrop, gap - nearest);
        }
        return (int)((total - bestDrop) % MOD);
    }
};
