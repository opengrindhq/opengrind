#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int minLines(vector<vector<int>>& points) {
        int n = points.size();
        int full = (1 << n) - 1;
        // through[i][j]: every point on the line through points i and j, one bit for each point
        vector<vector<int>> through(n, vector<int>(n, 0));
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                int x1 = points[i][0], y1 = points[i][1], x2 = points[j][0], y2 = points[j][1];
                for (int k = 0; k < n; k++) {
                    int x = points[k][0], y = points[k][1];
                    if ((x2 - x1) * (y - y1) == (y2 - y1) * (x - x1)) through[i][j] |= 1 << k;
                }
            }
        }
        const int INF = 1000000000;
        // best[mask]: fewest lines whose covered points are exactly mask
        vector<int> best(full + 1, INF);
        best[0] = 0;
        int answer = best[full];
        for (int mask = 0; mask < full; mask++) {
            if (best[mask] == INF) continue;
            int first = 0;
            while ((mask >> first) & 1) first++;
            int used = best[mask] + 1;
            // Some line must cover point first: one through it alone, or one through it and another point.
            for (int j = 0; j < n; j++) {
                int line = j == first ? 1 << first : through[first][j];
                int reached = mask | line;
                best[reached] = min(best[reached], used);
            }
            answer = best[full];
        }
        return answer;
    }
};
