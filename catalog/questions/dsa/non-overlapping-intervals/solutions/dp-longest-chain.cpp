#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int eraseOverlapIntervals(vector<vector<int>>& intervals) {
        vector<vector<int>> ordered = intervals;
        sort(ordered.begin(), ordered.end(), [](const vector<int>& a, const vector<int>& b) {
            return a[1] < b[1];
        });
        int n = (int)ordered.size();
        // best[i]: the most intervals that can stay when ordered[i] is the last of them.
        vector<int> best(n, 0);
        int longest = 0;
        for (int i = 0; i < n; i++) {
            int start = ordered[i][0];
            int before = 0;  // the longest chain that finishes by this start
            for (int j = 0; j < i; j++) {
                if (ordered[j][1] <= start) {
                    before = max(before, best[j]);
                }
            }
            best[i] = before + 1;
            longest = max(longest, best[i]);
        }
        int removed = n - longest;
        return removed;
    }
};
