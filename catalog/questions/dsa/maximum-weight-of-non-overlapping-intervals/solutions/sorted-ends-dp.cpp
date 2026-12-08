#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxWeight(vector<vector<int>>& intervals) {
        vector<vector<int>> items(intervals);
        sort(items.begin(), items.end(), [](const vector<int>& a, const vector<int>& b) { return a[1] < b[1]; });
        int n = items.size();
        vector<int> ends(n);
        for (int i = 0; i < n; i++) ends[i] = items[i][1];
        // previous[i] counts the intervals that end before interval i starts.
        vector<int> previous(n);
        for (int i = 0; i < n; i++) {
            previous[i] = lower_bound(ends.begin(), ends.end(), items[i][0]) - ends.begin();
        }
        // best[j] is the most weight from at most `picks` entries among the first j sorted intervals.
        vector<long long> best(n + 1, 0);
        for (int round = 0; round < 4; round++) {
            vector<long long> cur(n + 1, 0);
            for (int i = 0; i < n; i++) {
                cur[i + 1] = max(cur[i], items[i][2] + best[previous[i]]);
            }
            best = cur;
        }
        return best[n];
    }
};
