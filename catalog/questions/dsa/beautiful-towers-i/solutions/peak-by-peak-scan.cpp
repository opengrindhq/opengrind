#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumSumOfHeights(vector<int>& heights) {
        int n = heights.size();
        long long best = 0;
        for (int peak = 0; peak < n; peak++) {
            long long total = heights[peak];
            long long low = heights[peak];
            // Walk left: each tower keeps no more than the lowest tower passed so far.
            for (int j = peak - 1; j >= 0; j--) {
                low = min(low, (long long)heights[j]);
                total += low;
            }
            low = heights[peak];
            for (int j = peak + 1; j < n; j++) {
                low = min(low, (long long)heights[j]);
                total += low;
            }
            best = max(best, total);
        }
        return best;
    }
};
