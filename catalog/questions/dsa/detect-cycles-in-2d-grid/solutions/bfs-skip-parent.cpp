#include <array>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    bool containsCycle(vector<vector<char>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        vector<vector<bool>> seen(rows, vector<bool>(cols, false));
        int dr[] = {1, -1, 0, 0};
        int dc[] = {0, 0, 1, -1};
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (seen[r][c]) continue;
                seen[r][c] = true;
                queue<array<int, 4>> q;  // cell, then the cell it was reached from
                q.push({r, c, -1, -1});
                while (!q.empty()) {
                    array<int, 4> cur = q.front();
                    q.pop();
                    int x = cur[0], y = cur[1];
                    for (int k = 0; k < 4; k++) {
                        int nx = x + dr[k], ny = y + dc[k];
                        if (nx < 0 || nx >= rows || ny < 0 || ny >= cols || grid[nx][ny] != grid[x][y]) continue;
                        if (nx == cur[2] && ny == cur[3]) continue;
                        if (seen[nx][ny]) return true;
                        seen[nx][ny] = true;
                        q.push({nx, ny, x, y});
                    }
                }
            }
        }
        return false;
    }
};
