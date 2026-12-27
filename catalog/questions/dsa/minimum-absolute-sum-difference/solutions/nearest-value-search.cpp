#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minAbsoluteSumDiff(vector<int>& nums1, vector<int>& nums2) {
        const long long MOD = 1000000007LL;
        vector<int> ordered(nums1);
        sort(ordered.begin(), ordered.end());
        int n = ordered.size();
        long long total = 0;
        int bestSaving = 0;
        for (int i = 0; i < n; i++) {
            int value = nums1[i], target = nums2[i];
            int gap = abs(value - target);
            total += gap;
            // Find the first value at or above the target. lo ends at n when there is none.
            int lo = 0, hi = n;
            while (lo < hi) {
                int mid = lo + (hi - lo) / 2;
                if (ordered[mid] >= target) hi = mid;
                else lo = mid + 1;
            }
            // A side with no value counts as endlessly far away.
            int belowGap = lo > 0 ? target - ordered[lo - 1] : INT_MAX;
            int aboveGap = lo < n ? ordered[lo] - target : INT_MAX;
            int nearest = min(belowGap, aboveGap);
            int saving = gap - nearest;
            bestSaving = max(bestSaving, saving);
        }
        // Take the saving off first: the remainder alone can be smaller than the saving.
        return (int)((total - bestSaving) % MOD);
    }
};
