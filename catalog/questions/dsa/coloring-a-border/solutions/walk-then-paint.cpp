#include <algorithm>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> colorBorder(vector<vector<int>>& grid, int row, int col, int color) {
        int m = grid.size(), n = grid[0].size();
        int start = grid[row][col];
        int dr[] = {-1, 1, 0, 0};
        int dc[] = {0, 0, -1, 1};
        vector<vector<bool>> seen(m, vector<bool>(n, false));
        vector<pair<int, int>> border;
        queue<pair<int, int>> waiting;
        waiting.push({row, col});
        seen[row][col] = true;
        while (!waiting.empty()) {
            auto [r, c] = waiting.front();
            waiting.pop();
            vector<int> sides;  // the color above, below, left and right; 0 is off the grid
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                int side = nr >= 0 && nr < m && nc >= 0 && nc < n ? grid[nr][nc] : 0;
                sides.push_back(side);
                if (side == start && !seen[nr][nc]) {
                    seen[nr][nc] = true;
                    waiting.push({nr, nc});
                }
            }
            int same = count(sides.begin(), sides.end(), start);
            if (same < 4) border.push_back({r, c});
        }
        // Paint only after the walk, so every check above saw the original colors.
        for (auto& [i, j] : border) grid[i][j] = color;
        return grid;
    }
};
