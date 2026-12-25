#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minDifference(vector<int>& nums) {
        int n = nums.size();
        if (n <= 4) return 0;  // at most one value is left unchanged
        vector<int> values = nums;
        sort(values.begin(), values.end());
        int best = values[n - 1] - values[0];
        for (int bottom = 0; bottom < 4; bottom++) {
            int top = 3 - bottom;  // the moves not used at the bottom are used at the top
            int last = n - 1 - top;
            int low = values[bottom];
            int high = values[last];
            int gap = high - low;
            best = min(best, gap);
        }
        return best;
    }
};
