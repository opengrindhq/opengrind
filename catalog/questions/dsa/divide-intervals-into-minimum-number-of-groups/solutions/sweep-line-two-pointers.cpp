#include <vector>
#include <algorithm>

using namespace std;

class Solution {
public:
    int minGroups(vector<vector<int>>& intervals) {
        int n = intervals.size();
        vector<int> starts(n);
        vector<int> ends(n);
        for (int i = 0; i < n; i++) {
            starts[i] = intervals[i][0];
            ends[i] = intervals[i][1];
        }
        sort(starts.begin(), starts.end());
        sort(ends.begin(), ends.end());

        int s = 0, e = 0;
        int cur = 0, ans = 0;
        while (s < n) {
            int start = starts[s], end = ends[e];
            if (start <= end) { // at a tie the start goes first
                cur++;
                if (cur > ans) {
                    ans = cur;
                }
                s++;
            } else {
                cur--;
                e++;
            }
        }
        return ans;
    }
};
