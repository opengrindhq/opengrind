#include <vector>

using namespace std;

class Solution {
public:
    int minCost(vector<vector<int>>& grid) {
        int m = grid.size();
        int n = grid[0].size();
        const int INF = 1e9;
        vector<vector<int>> dist(m, vector<int>(n, INF));
        dist[0][0] = 0;

        int dr[4] = {0, 0, 1, -1};
        int dc[4] = {1, -1, 0, 0};

        for (int roundNo = 1; roundNo <= m * n; roundNo++) {
            vector<vector<int>> newDist = dist;
            bool changed = false;
            for (int r = 0; r < m; r++) {
                for (int c = 0; c < n; c++) {
                    if (dist[r][c] == INF) continue;
                    int curDir = grid[r][c];
                    for (int d = 0; d < 4; d++) {
                        int nr = r + dr[d];
                        int nc = c + dc[d];
                        if (nr >= 0 && nr < m && nc >= 0 && nc < n) {
                            int weight = (curDir == d + 1) ? 0 : 1;
                            if (dist[r][c] + weight < newDist[nr][nc]) {
                                newDist[nr][nc] = dist[r][c] + weight;
                                changed = true;
                            }
                        }
                    }
                }
            }
            dist = newDist;
            if (!changed) break;
        }
        return dist[m - 1][n - 1];
    }
};
