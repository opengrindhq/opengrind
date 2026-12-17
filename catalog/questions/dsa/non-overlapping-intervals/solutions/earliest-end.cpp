#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int eraseOverlapIntervals(vector<vector<int>>& intervals) {
        vector<vector<int>> ordered = intervals;
        sort(ordered.begin(), ordered.end(), [](const vector<int>& a, const vector<int>& b) {
            return a[1] < b[1];
        });
        int kept = 0;
        int lastEnd = INT_MIN;  // nothing is kept yet, so nothing is in the way
        for (const auto& iv : ordered) {
            int start = iv[0], end = iv[1];
            // Everything kept so far finishes by lastEnd, so one comparison is enough.
            if (start >= lastEnd) {
                kept++;
                lastEnd = end;
            }
        }
        int removed = (int)ordered.size() - kept;
        return removed;
    }
};
