#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxValueAfterReverse(vector<int>& nums) {
        int n = nums.size();
        long long total = 0;
        for (int i = 0; i + 1 < n; i++) total += abs(nums[i] - nums[i + 1]);

        // A piece that touches an end of the list changes one gap, the one at the cut.
        long long endGain = 0;
        for (int cut = 0; cut + 1 < n; cut++) {
            int before = nums[cut];
            int after = nums[cut + 1];
            long long oldGap = abs(before - after);
            // Reverse the front: nums[0] lands beside after.
            long long frontGap = abs(nums[0] - after);
            long long frontGain = frontGap - oldGap;
            // Reverse the back: nums[n - 1] lands beside before.
            long long backGap = abs(before - nums[n - 1]);
            long long backGain = backGap - oldGap;
            endGain = max(endGain, max(frontGain, backGain));
        }

        // A piece in the middle changes two gaps. Each gap is a bar on the number line.
        long long earliestEnd = INT_MAX;
        long long latestStart = INT_MIN;
        for (int pair = 0; pair + 1 < n; pair++) {
            long long start = min(nums[pair], nums[pair + 1]);
            long long end = max(nums[pair], nums[pair + 1]);
            earliestEnd = min(earliestEnd, end);
            latestStart = max(latestStart, start);
        }

        // Both new gaps cross the space between the two bars. Below zero, the bars overlap.
        long long space = latestStart - earliestEnd;
        long long middleGain = 2 * space;
        return total + max(endGain, middleGain);
    }
};
