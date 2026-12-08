#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minDays(vector<vector<int>>& grid) {
        if (countIslands(grid) != 1) {
            return 0;
        }
        int rows = grid.size(), cols = grid[0].size();
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 1) {
                    vector<vector<int>> flipped(grid);
                    flipped[r][c] = 0;
                    if (countIslands(flipped) != 1) {
                        return 1;
                    }
                }
            }
        }
        return 2;
    }

private:
    static int countIslands(const vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        vector<vector<bool>> seen(rows, vector<bool>(cols, false));
        const int dr[] = {-1, 1, 0, 0};
        const int dc[] = {0, 0, -1, 1};
        int islands = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 1 && !seen[r][c]) {
                    islands++;
                    seen[r][c] = true;
                    queue<pair<int, int>> pending;
                    pending.push({r, c});
                    while (!pending.empty()) {
                        auto [y, x] = pending.front();
                        pending.pop();
                        for (int k = 0; k < 4; k++) {
                            int ny = y + dr[k], nx = x + dc[k];
                            if (ny >= 0 && ny < rows && nx >= 0 && nx < cols && grid[ny][nx] == 1 && !seen[ny][nx]) {
                                seen[ny][nx] = true;
                                pending.push({ny, nx});
                            }
                        }
                    }
                }
            }
        }
        return islands;
    }
};
