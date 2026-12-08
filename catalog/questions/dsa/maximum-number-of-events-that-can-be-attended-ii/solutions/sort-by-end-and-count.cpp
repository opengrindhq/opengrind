#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxValue(vector<vector<int>>& events, int k) {
        vector<vector<int>> ordered = events;
        sort(ordered.begin(), ordered.end(),
             [](const vector<int>& a, const vector<int>& b) { return a[1] < b[1]; });
        int n = ordered.size();
        vector<int> ends(n);
        for (int i = 0; i < n; i++) {
            ends[i] = ordered[i][1];
        }
        // The events that end before this one starts are exactly the first ones in the sorted order.
        vector<int> before(n);
        for (int i = 0; i < n; i++) {
            before[i] = lower_bound(ends.begin(), ends.end(), ordered[i][0]) - ends.begin();
        }
        vector<long long> prev(n + 1, 0), cur(n + 1, 0);
        for (int c = 0; c < k; c++) {
            cur[0] = 0;
            for (int i = 0; i < n; i++) {
                cur[i + 1] = max(cur[i], (long long)ordered[i][2] + prev[before[i]]);
            }
            prev = cur;
        }
        return (int)prev[n];
    }
};
