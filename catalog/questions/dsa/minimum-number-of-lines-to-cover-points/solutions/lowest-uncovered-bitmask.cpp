#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int minLines(vector<vector<int>>& points) {
        int n = points.size();
        int full = (1 << n) - 1;
        // through[i][j]: the set of points on the line through points i and j
        vector<vector<int>> through(n, vector<int>(n, 0));
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                for (int k = 0; k < n; k++) {
                    int dx = points[j][0] - points[i][0], dy = points[j][1] - points[i][1];
                    int ex = points[k][0] - points[i][0], ey = points[k][1] - points[i][1];
                    if (dx * ey == dy * ex) through[i][j] |= 1 << k;
                }
        const int INF = 1000000000;
        vector<int> best(full + 1, INF);
        best[0] = 0;
        for (int mask = 0; mask < full; mask++) {
            if (best[mask] == INF) continue;
            int i = 0;
            while ((mask >> i) & 1) i++;
            for (int j = -1; j < n; j++) {
                if (j == i) continue;
                int cand = j < 0 ? (1 << i) : through[i][j];
                int nm = mask | cand;
                best[nm] = min(best[nm], best[mask] + 1);
            }
        }
        return best[full];
    }
};
