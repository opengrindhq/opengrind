#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> colorBorder(vector<vector<int>>& grid, int row, int col, int color) {
        int m = grid.size(), n = grid[0].size();
        int start = grid[row][col];
        int dr[] = {1, -1, 0, 0};
        int dc[] = {0, 0, 1, -1};
        vector<vector<bool>> seen(m, vector<bool>(n, false));
        vector<pair<int, int>> border;
        queue<pair<int, int>> q;
        q.push({row, col});
        seen[row][col] = true;
        while (!q.empty()) {
            int r = q.front().first, c = q.front().second;
            q.pop();
            bool onBorder = false;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= m || nc < 0 || nc >= n || grid[nr][nc] != start) {
                    onBorder = true;
                } else if (!seen[nr][nc]) {
                    seen[nr][nc] = true;
                    q.push({nr, nc});
                }
            }
            if (onBorder) border.push_back({r, c});
        }
        for (auto& cell : border) grid[cell.first][cell.second] = color;
        return grid;
    }
};
