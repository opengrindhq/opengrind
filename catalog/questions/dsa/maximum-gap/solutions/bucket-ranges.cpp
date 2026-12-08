#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maximumGap(vector<int>& nums) {
        int n = nums.size();
        if (n < 2) return 0;
        int lo = *min_element(nums.begin(), nums.end());
        int hi = *max_element(nums.begin(), nums.end());
        if (lo == hi) return 0;
        int size = (hi - lo + n - 2) / (n - 1);
        int count = (hi - lo) / size + 1;
        vector<int> lows(count), highs(count);
        vector<bool> used(count, false);
        for (int x : nums) {
            int b = (x - lo) / size;
            if (!used[b]) {
                used[b] = true;
                lows[b] = x;
                highs[b] = x;
            } else {
                lows[b] = min(lows[b], x);
                highs[b] = max(highs[b], x);
            }
        }
        int best = 0;
        int prev = 0;
        bool seen = false;
        for (int b = 0; b < count; b++) {
            if (!used[b]) continue;
            if (seen) best = max(best, lows[b] - prev);
            prev = highs[b];
            seen = true;
        }
        return best;
    }
};
