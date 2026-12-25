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
        // prev[b]: best total from the first b events, with one fewer pick.
        vector<long long> prev(n + 1, 0), cur(n + 1, 0);
        for (int count = 1; count <= k; count++) {
            for (int i = 0; i < n; i++) {
                int box = before[i];
                long long earlier = prev[box];  // best total that can come before this event
                long long take = ordered[i][2] + earlier;
                long long skip = cur[i];
                cur[i + 1] = max(take, skip);
            }
            prev = cur;
        }
        return (int)prev[n];
    }
};
