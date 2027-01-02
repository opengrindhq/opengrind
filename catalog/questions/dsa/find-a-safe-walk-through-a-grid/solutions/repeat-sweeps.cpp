#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool findSafeWalk(vector<vector<int>>& grid, int health) {
        int m = grid.size(), n = grid[0].size();
        const int INF = 1000000000;
        vector<vector<int>> best(m, vector<int>(n, INF));
        best[0][0] = grid[0][0];
        int di[4] = {-1, 1, 0, 0};
        int dj[4] = {0, 0, -1, 1};
        int sweep = 0;
        int lowered = 1;  // so that the first sweep runs
        while (lowered > 0) {
            sweep++;
            lowered = 0;
            for (int i = 0; i < m; i++) {
                for (int j = 0; j < n; j++) {
                    int lowest = INF;
                    for (int k = 0; k < 4; k++) {
                        int a = i + di[k], b = j + dj[k];
                        if (a < 0 || a >= m || b < 0 || b >= n) continue;
                        lowest = min(lowest, best[a][b]);
                    }
                    int cost = lowest + grid[i][j];
                    if (cost < best[i][j]) {
                        best[i][j] = cost;
                        lowered++;
                    }
                }
            }
        }
        return best[m - 1][n - 1] < health;
    }
};
