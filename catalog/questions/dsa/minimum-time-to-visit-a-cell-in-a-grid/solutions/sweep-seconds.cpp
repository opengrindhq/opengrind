#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumTime(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        int limit = 0;
        for (auto& row : grid) limit = max(limit, *max_element(row.begin(), row.end()));
        limit += 2 * m * n + 2;
        int dr[4] = {1, -1, 0, 0}, dc[4] = {0, 0, 1, -1};
        // reach: every cell you could be standing on at second t.
        vector<pair<int, int>> reach = {{0, 0}};
        // added[r][c]: the last second the cell was put in a set, so it goes in once.
        vector<vector<int>> added(m, vector<int>(n, -1));
        added[0][0] = 0;
        for (int t = 0; t < limit; t++) {
            if (added[m - 1][n - 1] == t) return t;
            int step = t + 1;  // every move lands one second later
            vector<pair<int, int>> nxt;
            for (auto [r, c] : reach) {
                for (int d = 0; d < 4; d++) {
                    int nr = r + dr[d], nc = c + dc[d];
                    if (nr < 0 || nr >= m || nc < 0 || nc >= n) continue;
                    if (grid[nr][nc] <= step && added[nr][nc] != step) {
                        added[nr][nc] = step;
                        nxt.push_back({nr, nc});
                    }
                }
            }
            if (nxt.empty()) return -1;  // nowhere to step, and you can't stay
            reach = move(nxt);
        }
        return -1;
    }
};
