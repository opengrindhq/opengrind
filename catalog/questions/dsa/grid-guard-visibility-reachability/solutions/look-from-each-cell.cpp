#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool canReach(vector<vector<int>>& grid, int targetRow, int targetCol) {
        int n = grid.size(), m = grid[0].size();
        int ways[4][2] = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        vector<vector<bool>> safe(n, vector<bool>(m, false));
        // Each empty cell looks along four lines. It is safe when no look ends at a guard.
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < m; c++) {
                if (grid[r][c] != 0) continue;
                vector<pair<int, int>> stops;  // where each look from this cell ended
                bool guarded = false;
                for (auto& way : ways) {
                    int dr = way[0], dc = way[1];
                    int rr = r + dr, cc = c + dc;
                    while (rr >= 0 && rr < n && cc >= 0 && cc < m && grid[rr][cc] == 0) {
                        rr += dr;
                        cc += dc;
                    }
                    stops.push_back({rr, cc});
                    if (rr >= 0 && rr < n && cc >= 0 && cc < m && grid[rr][cc] == 2) {
                        guarded = true;
                        break;
                    }
                }
                safe[r][c] = !guarded;
            }
        }
        // Enter at every safe corner and spread over safe cells only.
        if (!safe[targetRow][targetCol]) return false;
        vector<vector<bool>> visited(n, vector<bool>(m, false));
        queue<pair<int, int>> queue;
        int corners[4][2] = {{0, 0}, {0, m - 1}, {n - 1, 0}, {n - 1, m - 1}};
        for (auto& corner : corners) {
            int row = corner[0], col = corner[1];
            if (safe[row][col] && !visited[row][col]) {
                visited[row][col] = true;
                queue.push({row, col});
            }
        }
        while (!queue.empty()) {
            auto [row, col] = queue.front();
            queue.pop();
            if (row == targetRow && col == targetCol) return true;
            vector<pair<int, int>> added;
            for (auto& way : ways) {
                int nr = row + way[0], nc = col + way[1];
                if (nr >= 0 && nr < n && nc >= 0 && nc < m && !visited[nr][nc] && safe[nr][nc]) {
                    visited[nr][nc] = true;
                    added.push_back({nr, nc});
                }
            }
            for (auto& cell : added) queue.push(cell);
        }
        return false;
    }
};
