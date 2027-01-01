#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minRectanglesToCoverPoints(vector<vector<int>>& points, int w) {
        vector<vector<int>> remaining = points;
        int count = 0;
        while (!remaining.empty()) {
            // Read every point left to find the smallest x.
            int start = remaining[0][0];
            for (auto& point : remaining) start = min(start, point[0]);
            long long reach = (long long)start + w;
            vector<vector<int>> covered;
            vector<vector<int>> kept;
            for (auto& point : remaining) {
                if (point[0] <= reach) covered.push_back(point);
                else kept.push_back(point);
            }
            remaining = kept;
            count++;
        }
        return count;
    }
};
