#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestDistance(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<vector<int>> total(m, vector<int>(n, 0)), reach(m, vector<int>(n, 0));
        int dr[4] = {1, -1, 0, 0}, dc[4] = {0, 0, 1, -1};
        int buildings = 0;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] != 1) continue;
                buildings++;
                vector<vector<int>> dist(m, vector<int>(n, -1));
                dist[r][c] = 0;
                queue<pair<int, int>> q;
                q.push({r, c});
                while (!q.empty()) {
                    pair<int, int> cur = q.front();
                    q.pop();
                    for (int k = 0; k < 4; k++) {
                        int nx = cur.first + dr[k], ny = cur.second + dc[k];
                        if (nx < 0 || ny < 0 || nx >= m || ny >= n) continue;
                        if (grid[nx][ny] != 0 || dist[nx][ny] != -1) continue;
                        dist[nx][ny] = dist[cur.first][cur.second] + 1;
                        total[nx][ny] += dist[nx][ny];
                        reach[nx][ny]++;
                        q.push({nx, ny});
                    }
                }
            }
        }

        int best = -1;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 0 && reach[r][c] == buildings) {
                    if (best == -1 || total[r][c] < best) best = total[r][c];
                }
            }
        }
        return best;
    }
};
