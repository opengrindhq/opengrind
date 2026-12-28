#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minAbsoluteSumDiff(vector<int>& nums1, vector<int>& nums2) {
        const long long MOD = 1000000007LL;
        long long total = 0;
        int bestSaving = 0;
        for (size_t i = 0; i < nums1.size(); i++) {
            int value = nums1[i], target = nums2[i];
            int gap = abs(value - target);
            total += gap;
            // The value already here is one of the copies, so nearest never ends above gap.
            int nearest = INT_MAX;
            for (int copy : nums1) {
                int newGap = abs(copy - target);
                nearest = min(nearest, newGap);
            }
            int saving = gap - nearest;
            bestSaving = max(bestSaving, saving);
        }
        return (int)((total - bestSaving) % MOD);
    }
};
