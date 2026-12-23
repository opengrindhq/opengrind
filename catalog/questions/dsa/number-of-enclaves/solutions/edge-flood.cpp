#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int numEnclaves(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<vector<bool>> reached(m, vector<bool>(n, false));
        std::queue<pair<int, int>> queue;
        // Land on the edge can walk off in one step, so all of it is reached at the start.
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                bool onEdge = r == 0 || r == m - 1 || c == 0 || c == n - 1;
                if (onEdge && grid[r][c] == 1) {
                    reached[r][c] = true;
                    queue.push({r, c});
                }
            }
        }
        int dy[4] = {1, -1, 0, 0};
        int dx[4] = {0, 0, 1, -1};
        while (!queue.empty()) {
            auto [y, x] = queue.front();
            queue.pop();
            // Land on one of its four sides, not reached yet, can walk off through this cell.
            for (int k = 0; k < 4; k++) {
                int ny = y + dy[k], nx = x + dx[k];
                if (ny >= 0 && ny < m && nx >= 0 && nx < n && grid[ny][nx] == 1 && !reached[ny][nx]) {
                    reached[ny][nx] = true;
                    queue.push({ny, nx});
                }
            }
        }
        int count = 0;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 1 && !reached[r][c]) count++;
            }
        }
        return count;
    }
};
