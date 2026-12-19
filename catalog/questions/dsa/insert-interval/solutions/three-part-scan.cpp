#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> insert(vector<vector<int>>& intervals, vector<int>& newInterval) {
        vector<vector<int>> result;
        int start = newInterval[0], end = newInterval[1];
        size_t i = 0, n = intervals.size();
        // Intervals that end before the new one starts stay as they are.
        while (i < n && intervals[i][1] < start) {
            result.push_back(intervals[i]);
            i++;
        }
        // Every interval that overlaps or touches the new one is merged into it.
        while (i < n && intervals[i][0] <= end) {
            const vector<int>& current = intervals[i];
            start = min(start, current[0]);
            end = max(end, current[1]);
            i++;
        }
        result.push_back({start, end});
        // The rest start after the merged interval ends, so they are copied unchanged.
        while (i < n) {
            result.push_back(intervals[i]);
            i++;
        }
        return result;
    }
};
