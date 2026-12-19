#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool canAttendAllMeetings(vector<vector<int>>& intervals) {
        vector<vector<int>> ordered = intervals;
        sort(ordered.begin(), ordered.end());
        for (size_t i = 1; i < ordered.size(); i++) {
            int prev_end = ordered[i - 1][1];
            int start = ordered[i][0];
            if (start < prev_end) return false;
        }
        return true;
    }
};
