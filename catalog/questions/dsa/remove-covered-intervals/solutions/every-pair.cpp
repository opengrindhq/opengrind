#include <vector>
using namespace std;

class Solution {
public:
    int removeCoveredIntervals(vector<vector<int>>& intervals) {
        int n = intervals.size(), kept = 0;
        for (int i = 0; i < n; i++) {
            int start = intervals[i][0], end = intervals[i][1];
            int cover = -1;  // the position of the first interval found that covers this one
            for (int j = 0; j < n; j++) {
                if (j != i && intervals[j][0] <= start && end <= intervals[j][1]) {
                    cover = j;
                    break;
                }
            }
            if (cover == -1) kept++;
        }
        return kept;
    }
};
