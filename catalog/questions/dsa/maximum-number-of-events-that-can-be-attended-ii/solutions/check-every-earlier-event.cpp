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
        // prev[b]: best total from the first b events, with one fewer pick.
        vector<long long> prev(n + 1, 0), cur(n + 1, 0);
        for (int count = 1; count <= k; count++) {
            for (int i = 0; i < n; i++) {
                int start = ordered[i][0], value = ordered[i][2];
                int box = 0;  // box 0 is no events, so this event would stand alone
                for (int j = 0; j < i; j++) {
                    if (ordered[j][1] < start && prev[j + 1] >= prev[box]) {
                        box = j + 1;
                    }
                }
                long long earlier = prev[box];  // best total that can come before this event
                long long take = value + earlier;
                long long skip = cur[i];
                cur[i + 1] = max(take, skip);
            }
            prev = cur;
        }
        return (int)prev[n];
    }
};
