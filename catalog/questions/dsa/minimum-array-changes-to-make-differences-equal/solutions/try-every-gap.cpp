#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minChanges(vector<int>& nums, int k) {
        int n = nums.size();
        int pairs = n / 2;
        vector<int> gaps, reaches;
        for (int i = 0; i < pairs; i++) {
            int low = min(nums[i], nums[n - 1 - i]);
            int high = max(nums[i], nums[n - 1 - i]);
            int gap = high - low;
            int keepHigh = high;    // keep the high value: the other can drop to 0, the widest gap this way
            int keepLow = k - low;  // keep the low value: the other can rise to k
            int reach = max(keepHigh, keepLow);  // one change makes any gap from 0 up to this
            gaps.push_back(gap);
            reaches.push_back(reach);
        }
        int best = 2 * pairs;
        for (int x = 0; x <= k; x++) {
            int total = 0;
            for (int i = 0; i < pairs; i++) {
                // A pair costs 0 when its gap is x already, 1 when one change can make x, and 2 otherwise.
                total += gaps[i] == x ? 0 : x <= reaches[i] ? 1 : 2;
            }
            best = min(best, total);
        }
        return best;
    }
};
