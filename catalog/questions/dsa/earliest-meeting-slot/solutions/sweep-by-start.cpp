#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int earliestSlot(vector<vector<int>>& intervals, int duration) {
        vector<vector<int>> meetings = intervals;
        sort(meetings.begin(), meetings.end());
        int cursor = 0; // every start before this one has been ruled out
        for (const auto& meeting : meetings) {
            int start = meeting[0], end = meeting[1];
            int gap = start - cursor; // the free time before this meeting, below 0 when they overlap
            if (gap >= duration) return cursor;
            cursor = max(cursor, end);
        }
        int rest = 1440 - cursor; // the free time after the last meeting
        return rest >= duration ? cursor : -1;
    }
};
