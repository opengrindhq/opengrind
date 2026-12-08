#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool canReach(vector<vector<int>>& grid, int targetRow, int targetCol) {
        int n = grid.size(), m = grid[0].size();
        vector<vector<bool>> seen(n, vector<bool>(m, false));
        int dr[4] = {1, -1, 0, 0};
        int dc[4] = {0, 0, 1, -1};
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < m; c++) {
                if (grid[r][c] != 2) continue;
                for (int d = 0; d < 4; d++) {
                    int rr = r + dr[d], cc = c + dc[d];
                    while (rr >= 0 && rr < n && cc >= 0 && cc < m && grid[rr][cc] == 0) {
                        seen[rr][cc] = true;
                        rr += dr[d];
                        cc += dc[d];
                    }
                }
            }
        }
        auto safe = [&](int r, int c) { return grid[r][c] == 0 && !seen[r][c]; };
        if (!safe(targetRow, targetCol)) return false;
        vector<vector<bool>> visited(n, vector<bool>(m, false));
        queue<pair<int, int>> q;
        int corners[4][2] = {{0, 0}, {0, m - 1}, {n - 1, 0}, {n - 1, m - 1}};
        for (auto& corner : corners) {
            int r = corner[0], c = corner[1];
            if (safe(r, c) && !visited[r][c]) {
                visited[r][c] = true;
                q.push({r, c});
            }
        }
        while (!q.empty()) {
            int r = q.front().first, c = q.front().second;
            q.pop();
            if (r == targetRow && c == targetCol) return true;
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr >= 0 && nr < n && nc >= 0 && nc < m && !visited[nr][nc] && safe(nr, nc)) {
                    visited[nr][nc] = true;
                    q.push({nr, nc});
                }
            }
        }
        return false;
    }
};
