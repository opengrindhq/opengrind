#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int earliestSlot(vector<vector<int>>& intervals, int duration) {
        vector<vector<int>> meetings = intervals;
        sort(meetings.begin(), meetings.end());
        int cursor = 0;
        for (const auto& m : meetings) {
            if (m[0] - cursor >= duration) return cursor;
            cursor = max(cursor, m[1]);
        }
        return 1440 - cursor >= duration ? cursor : -1;
    }
};
