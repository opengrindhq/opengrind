#include <vector>
using namespace std;

class Solution {
public:
    int orangesRotting(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        vector<vector<int>> tray = grid;
        int dr[4] = {-1, 1, 0, 0};
        int dc[4] = {0, 0, -1, 1};
        int minutes = 0;
        while (true) {
            // Collect first, so the oranges that rot this minute can't pass the rot on within it.
            vector<pair<int, int>> rotting;
            for (int r = 0; r < rows; r++) {
                for (int c = 0; c < cols; c++) {
                    if (tray[r][c] != 1) continue;
                    for (int d = 0; d < 4; d++) {
                        int nr = r + dr[d], nc = c + dc[d];
                        if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && tray[nr][nc] == 2) {
                            rotting.push_back({r, c});
                            break;
                        }
                    }
                }
            }
            if (rotting.empty()) break;
            for (auto [r, c] : rotting) tray[r][c] = 2;
            minutes++;
        }
        for (auto& row : tray) {
            for (int cell : row) {
                if (cell == 1) return -1;
            }
        }
        return minutes;
    }
};
