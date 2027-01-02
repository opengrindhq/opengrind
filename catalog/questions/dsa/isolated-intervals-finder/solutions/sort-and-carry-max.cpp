#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findIsolated(vector<vector<int>>& intervals) {
        vector<vector<int>> order = intervals;
        sort(order.begin(), order.end());
        int n = order.size();
        vector<vector<int>> result;
        int largestEnd = -1;
        for (int i = 0; i < n; i++) {
            int start = order[i][0], end = order[i][1];
            // After the last interval nothing starts, so use a point just past its end.
            int nextStart = i + 1 < n ? order[i + 1][0] : end + 1;
            bool hitsEarlier = largestEnd >= start;
            bool hitsLater = nextStart <= end;
            if (!hitsEarlier && !hitsLater) result.push_back({start, end});
            largestEnd = max(largestEnd, end);
        }
        return result;
    }
};
