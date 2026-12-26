#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int removeCoveredIntervals(vector<vector<int>>& intervals) {
        vector<vector<int>> order = intervals;
        sort(order.begin(), order.end(), [](const vector<int>& x, const vector<int>& y) {
            if (x[0] != y[0]) return x[0] < y[0];
            return x[1] > y[1];
        });
        int kept = 0, furthest = -1;
        for (const vector<int>& interval : order) {
            int end = interval[1];
            if (end > furthest) {
                kept++;
                furthest = end;
            }
        }
        return kept;
    }
};
