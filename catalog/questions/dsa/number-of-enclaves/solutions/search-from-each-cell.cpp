#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int numEnclaves(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<pair<int, int>> land;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 1) land.push_back({r, c});
            }
        }
        int dy[4] = {1, -1, 0, 0};
        int dx[4] = {0, 0, 1, -1};
        int count = 0;
        for (auto [r, c] : land) {
            // Search outward through land from this cell until some land cell lies on the edge.
            vector<vector<bool>> seen(m, vector<bool>(n, false));
            seen[r][c] = true;
            std::queue<pair<int, int>> queue;
            queue.push({r, c});
            bool escaped = false;
            while (!queue.empty()) {
                auto [y, x] = queue.front();
                queue.pop();
                if (y == 0 || y == m - 1 || x == 0 || x == n - 1) {
                    escaped = true;
                    break;
                }
                for (int k = 0; k < 4; k++) {
                    int ny = y + dy[k], nx = x + dx[k];
                    if (grid[ny][nx] == 1 && !seen[ny][nx]) {
                        seen[ny][nx] = true;
                        queue.push({ny, nx});
                    }
                }
            }
            if (!escaped) count++;
        }
        return count;
    }
};
