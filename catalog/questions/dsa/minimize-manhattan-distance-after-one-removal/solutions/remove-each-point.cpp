#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumDistance(vector<vector<int>>& points) {
        int n = points.size();
        int best = INT_MAX;
        for (int removed = 0; removed < n; removed++) {
            // widest is the distance of the two remaining points that are farthest apart.
            int widest = 0;
            for (int i = 0; i < n; i++) {
                if (i == removed) continue;
                for (int j = 0; j < n; j++) {
                    if (j == removed) continue;
                    widest = max(widest, abs(points[i][0] - points[j][0]) + abs(points[i][1] - points[j][1]));
                }
            }
            best = min(best, widest);
        }
        return best;
    }
};
