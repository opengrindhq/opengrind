#include <vector>
#include <queue>
#include <tuple>
#include <algorithm>

using namespace std;

class Solution {
public:
    int maximumSafenessFactor(vector<vector<int>>& grid) {
        int n = grid.size();
        if (grid[0][0] == 1 || grid[n - 1][n - 1] == 1) {
            return 0;
        }

        vector<vector<int>> dist(n, vector<int>(n, -1));
        queue<pair<int, int>> q;
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 1) {
                    dist[r][c] = 0;
                    q.push({r, c});
                }
            }
        }

        int dirs[4][2] = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        while (!q.empty()) {
            auto [r, c] = q.front();
            q.pop();
            int d = dist[r][c];
            for (auto& dir : dirs) {
                int nr = r + dir[0];
                int nc = c + dir[1];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && dist[nr][nc] == -1) {
                    dist[nr][nc] = d + 1;
                    q.push({nr, nc});
                }
            }
        }

        priority_queue<tuple<int, int, int>> pq;
        vector<vector<int>> maxSafe(n, vector<int>(n, -1));
        pq.push({dist[0][0], 0, 0});
        maxSafe[0][0] = dist[0][0];

        while (!pq.empty()) {
            auto [d, r, c] = pq.top();
            pq.pop();
            if (d < maxSafe[r][c]) continue;
            if (r == n - 1 && c == n - 1) {
                return d;
            }
            for (auto& dir : dirs) {
                int nr = r + dir[0];
                int nc = c + dir[1];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n) {
                    int nxt = min(d, dist[nr][nc]);
                    if (nxt > maxSafe[nr][nc]) {
                        maxSafe[nr][nc] = nxt;
                        pq.push({nxt, nr, nc});
                    }
                }
            }
        }

        return 0;
    }
};
