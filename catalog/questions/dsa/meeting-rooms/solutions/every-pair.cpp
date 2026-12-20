#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool canAttendAllMeetings(vector<vector<int>>& intervals) {
        for (size_t i = 0; i < intervals.size(); i++) {
            for (size_t j = i + 1; j < intervals.size(); j++) {
                const vector<int>& a = intervals[i];
                const vector<int>& b = intervals[j];
                // Both meetings are running from the later start to the earlier end, if that stretch is not empty.
                int later_start = max(a[0], b[0]);
                int earlier_end = min(a[1], b[1]);
                if (later_start < earlier_end) return false;
            }
        }
        return true;
    }
};
