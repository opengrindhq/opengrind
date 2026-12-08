#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumDistance(vector<vector<int>>& points) {
        int n = points.size();
        vector<int> sums(n), diffs(n);
        for (int i = 0; i < n; i++) {
            sums[i] = points[i][0] + points[i][1];
            diffs[i] = points[i][0] - points[i][1];
        }
        // Removing a point that is not an extreme in either list leaves both spreads as they were.
        vector<int> candidates = {
            (int)(max_element(sums.begin(), sums.end()) - sums.begin()),
            (int)(min_element(sums.begin(), sums.end()) - sums.begin()),
            (int)(max_element(diffs.begin(), diffs.end()) - diffs.begin()),
            (int)(min_element(diffs.begin(), diffs.end()) - diffs.begin())};
        int best = INT_MAX;
        for (int removed : candidates) {
            int sumLo = INT_MAX, sumHi = INT_MIN, diffLo = INT_MAX, diffHi = INT_MIN;
            for (int i = 0; i < n; i++) {
                if (i == removed) continue;
                sumLo = min(sumLo, sums[i]);
                sumHi = max(sumHi, sums[i]);
                diffLo = min(diffLo, diffs[i]);
                diffHi = max(diffHi, diffs[i]);
            }
            best = min(best, max(sumHi - sumLo, diffHi - diffLo));
        }
        return best;
    }
};
