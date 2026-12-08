#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int closedIsland(vector<vector<int>>& grid) {
        int rows = grid.size();
        int cols = grid[0].size();
        vector<vector<bool>> seen(rows, vector<bool>(cols, false));
        const int dr[4] = {-1, 1, 0, 0};
        const int dc[4] = {0, 0, -1, 1};

        auto flood = [&](int r0, int c0) {
            seen[r0][c0] = true;
            vector<pair<int, int>> pending{{r0, c0}};
            while (!pending.empty()) {
                pair<int, int> cell = pending.back();
                pending.pop_back();
                for (int k = 0; k < 4; k++) {
                    int nr = cell.first + dr[k];
                    int nc = cell.second + dc[k];
                    if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] == 0 && !seen[nr][nc]) {
                        seen[nr][nc] = true;
                        pending.push_back({nr, nc});
                    }
                }
            }
        };

        // Land that touches the edge is never closed, so mark all of it first.
        for (int r = 0; r < rows; r++) {
            for (int c : {0, cols - 1}) {
                if (grid[r][c] == 0 && !seen[r][c]) flood(r, c);
            }
        }
        for (int c = 0; c < cols; c++) {
            for (int r : {0, rows - 1}) {
                if (grid[r][c] == 0 && !seen[r][c]) flood(r, c);
            }
        }

        // Whatever land is still unmarked is closed: one flood per island.
        int count = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 0 && !seen[r][c]) {
                    flood(r, c);
                    count++;
                }
            }
        }
        return count;
    }
};
