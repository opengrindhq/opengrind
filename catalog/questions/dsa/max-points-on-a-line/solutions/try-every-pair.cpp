#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPoints(vector<vector<int>>& points) {
        int n = points.size();
        int best = min(n, 2);
        for (int i = 0; i < n; i++) {
            int x1 = points[i][0], y1 = points[i][1];
            for (int j = i + 1; j < n; j++) {
                int x2 = points[j][0], y2 = points[j][1];
                int dx = x2 - x1, dy = y2 - y1;
                int count = 0;
                for (auto& p : points) {
                    if (dx * (p[1] - y1) == dy * (p[0] - x1)) count++;
                }
                best = max(best, count);
            }
        }
        return best;
    }
};
