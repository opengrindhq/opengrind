#include <queue>
#include <vector>
using namespace std;

class Solution {
    struct Cell {
        int r, c, t;
    };

public:
    int orangesRotting(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        vector<vector<int>> tray = grid;
        std::queue<Cell> queue;
        int fresh = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (tray[r][c] == 2) queue.push({r, c, 0});
                else if (tray[r][c] == 1) fresh++;
            }
        }
        int minutes = 0;
        int dr[4] = {-1, 1, 0, 0};
        int dc[4] = {0, 0, -1, 1};
        while (!queue.empty()) {
            auto [r, c, t] = queue.front();
            queue.pop();
            minutes = max(minutes, t);
            int nt = t + 1;
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && tray[nr][nc] == 1) {
                    tray[nr][nc] = 2;
                    fresh--;
                    queue.push({nr, nc, nt});
                }
            }
        }
        return fresh == 0 ? minutes : -1;
    }
};
