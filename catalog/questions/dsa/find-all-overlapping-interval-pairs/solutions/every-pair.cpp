#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findOverlappingPairs(vector<vector<int>>& intervals) {
        int n = intervals.size();
        vector<vector<int>> pairs;
        for (int i = 0; i < n; i++) {
            int start = intervals[i][0], end = intervals[i][1];
            for (int j = i + 1; j < n; j++) {
                if (intervals[j][0] < end && start < intervals[j][1]) pairs.push_back({i, j});
            }
        }
        return pairs;
    }
};
