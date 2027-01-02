#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int leastScore(vector<int>& values) {
        vector<int> ordered = values;
        sort(ordered.begin(), ordered.end());
        int n = ordered.size();
        int best = ordered[n - 1] - ordered[0];
        // Two values are changed: `start` of them are the smallest, the rest are the largest.
        for (int start = 0; start < 3; start++) {
            int end = start + n - 3;
            int spread = ordered[end] - ordered[start];
            best = min(best, spread);
        }
        // A changed value can copy a kept one, so the low score is 0 and the spread is the whole score.
        return best;
    }
};
