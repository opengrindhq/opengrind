#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findIsolated(vector<vector<int>>& intervals) {
        int n = intervals.size();
        vector<vector<int>> result;
        for (int i = 0; i < n; i++) {
            int start = intervals[i][0], end = intervals[i][1];
            bool clear = true;
            for (int j = 0; j < n; j++) {
                int otherStart = intervals[j][0], otherEnd = intervals[j][1];
                if (i != j && start <= otherEnd && otherStart <= end) {
                    clear = false;
                    break;
                }
            }
            if (clear) result.push_back({start, end});
        }
        sort(result.begin(), result.end());
        return result;
    }
};
