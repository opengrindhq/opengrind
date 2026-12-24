#include <array>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestBridge(vector<vector<int>>& grid) {
        int n = grid.size();
        int dr[4] = {1, -1, 0, 0};
        int dc[4] = {0, 0, 1, -1};
        int sr = -1, sc = -1;
        for (int r = 0; r < n && sr < 0; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 1) {
                    sr = r;
                    sc = c;
                    break;
                }
            }
        }
        // Collect the first island.
        vector<vector<bool>> mine(n, vector<bool>(n, false));
        mine[sr][sc] = true;
        vector<pair<int, int>> island = {{sr, sc}};
        vector<pair<int, int>> stack = {{sr, sc}};
        while (!stack.empty()) {
            auto [r, c] = stack.back();
            stack.pop_back();
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && grid[nr][nc] == 1 && !mine[nr][nc]) {
                    mine[nr][nc] = true;
                    island.push_back({nr, nc});
                    stack.push_back({nr, nc});
                }
            }
        }
        int best = -1;
        for (auto& origin : island) {
            // A separate search from this one cell, through water only, stopping at the first step onto the other island.
            vector<vector<bool>> seen(n, vector<bool>(n, false));
            seen[origin.first][origin.second] = true;
            std::queue<array<int, 3>> queue;
            queue.push({origin.first, origin.second, 0});
            int found = -1;
            while (!queue.empty() && found < 0) {
                auto [r, c, flips] = queue.front();
                queue.pop();
                for (int k = 0; k < 4; k++) {
                    int nr = r + dr[k], nc = c + dc[k];
                    if (nr < 0 || nr >= n || nc < 0 || nc >= n || mine[nr][nc] || seen[nr][nc]) continue;
                    if (grid[nr][nc] == 1) {
                        found = flips;
                        break;
                    }
                    seen[nr][nc] = true;
                    queue.push({nr, nc, flips + 1});
                }
            }
            if (found >= 0 && (best < 0 || found < best)) best = found;
        }
        return best;
    }
};
