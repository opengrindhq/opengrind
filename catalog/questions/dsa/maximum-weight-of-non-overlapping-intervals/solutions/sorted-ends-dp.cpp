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
        // before[i]: how many intervals end before item i starts. They are the first ones in the sorted order.
        vector<int> before(n);
        for (int i = 0; i < n; i++) {
            before[i] = lower_bound(ends.begin(), ends.end(), items[i][0]) - ends.begin();
        }
        // best[j]: the most weight from the first j items, with the picks allowed so far.
        vector<long long> best(n + 1, 0);
        for (int picks = 1; picks <= 4; picks++) {
            vector<long long> cur(n + 1, 0);
            // take[i]: the most weight when item i is the last pick, so the others end before it starts.
            vector<long long> take(n);
            for (int i = 0; i < n; i++) take[i] = items[i][2] + best[before[i]];
            for (int i = 0; i < n; i++) cur[i + 1] = max(cur[i], take[i]);
            best = cur;
        }
        return best[n];
    }
};
